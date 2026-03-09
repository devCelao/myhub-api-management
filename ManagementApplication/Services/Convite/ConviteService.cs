using DomainObjects.Enums;
using ManagementDomain.Entities.Identity;
using ManagementDomain.Entities.Invite;
using ManagementDomain.Entities.Organization;
using ManagementInfrastructure.Repositories;
using MicroserviceCore.Respostas;
using MicroserviceCore.Services;

namespace ManagementApplication.Services.Convite;
/// <summary>
/// Interface para serviços relacionados a convites
/// </summary>
public interface IConviteService
{
    /// <summary>
    /// Cria um convite para um usuário entrar em um workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="email">Email do convidado</param>
    /// <param name="idPerfil">ID do perfil que será atribuído</param>
    Task<RespostaProcessamento> CriarConviteAsync(Guid idWorkspace, string email, Guid idPerfil);

    /// <summary>
    /// Aceita um convite e cria o vínculo do usuário com o workspace
    /// </summary>
    /// <param name="token">Token do convite</param>
    /// <param name="nome">Nome do usuário (obrigatório se for novo usuário)</param>
    /// <param name="cpf">CPF do usuário (obrigatório se for novo usuário)</param>
    Task<RespostaProcessamento> AceitarConviteAsync(string token, string? nome = null, string? cpf = null);

    /// <summary>
    /// Recusa um convite
    /// </summary>
    /// <param name="token">Token do convite</param>
    Task<RespostaProcessamento> RecusarConviteAsync(string token);

    /// <summary>
    /// Lista todos os convites pendentes de um workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    Task<RespostaProcessamento> ListarConvitesPendentesAsync(Guid idWorkspace);

    /// <summary>
    /// Expira convites antigos (job automático)
    /// </summary>
    /// <returns>Número de convites expirados</returns>
    Task<int> ExpirarConvitesAntigosAsync();
}
/// <summary>
/// Service para gerenciamento de convites
/// </summary>
public class ConviteService(IManagementUnitOfWork uow) : BaseContextService, IConviteService
{
    private readonly IManagementUnitOfWork _uow = uow;

    /// <summary>
    /// Cria um convite para um usuário entrar em um workspace
    /// </summary>
    public async Task<RespostaProcessamento> CriarConviteAsync(Guid idWorkspace, string email, Guid idPerfil)
    {
        // 1. Validações básicas
        if (string.IsNullOrWhiteSpace(email))
        {
            AddErroProcessamento("Email é obrigatório.");
            return RetornaProcessamento();
        }

        // 2. Validar se workspace existe
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Validar se perfil existe e pertence ao workspace
        var perfilPertence = await _uow.Perfis.PerfilPertenceAoWorkspace(idPerfil, idWorkspace);
        if (!perfilPertence)
        {
            AddErroProcessamento("Perfil não encontrado ou não pertence a este workspace.");
            return RetornaProcessamento();
        }

        // 4. Verificar se já existe convite pendente para este email neste workspace
        var convitePendenteExiste = await _uow.Convites.ExisteConvitePendente(email, idWorkspace);
        if (convitePendenteExiste)
        {
            AddErroProcessamento("Já existe um convite pendente para este email neste workspace.");
            return RetornaProcessamento();
        }

        // 5. Verificar se o email já está cadastrado
        var usuarioExistente = await _uow.Usuarios.ObterPorEmail(email);
        if (usuarioExistente != null)
        {
            // 5.1. Verificar se usuário aceita convites
            if (!usuarioExistente.IndAceitaConvite)
            {
                AddErroProcessamento("Este usuário não aceita convites para outros workspaces.");
                return RetornaProcessamento();
            }

            // 5.2. Verificar se usuário já está no workspace
            var vinculoExiste = await _uow.UsuariosWorkspace.ObterVinculo(usuarioExistente.IdUsuario, idWorkspace);
            if (vinculoExiste != null)
            {
                AddErroProcessamento("Este usuário já faz parte deste workspace.");
                return RetornaProcessamento();
            }
        }

        // 6. Criar convite
        var convite = new ConviteUsuarioWorkspace
        {
            IdConvite = Guid.NewGuid(),
            IdWorkspace = idWorkspace,
            IdPerfil = idPerfil,
            Email = email,
            Token = GerarTokenConvite(),
            StatusConvite = StatusConvite.Pendente,
            TokenCreatedAt = DateTime.UtcNow,
            TokenExpiresAt = DateTimeOffset.UtcNow.AddDays(7), // Expira em 7 dias
            IsUsed = false
        };
        _uow.Convites.Adicionar(convite);

        // 7. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao criar convite. Tente novamente.");
            return RetornaProcessamento();
        }

        // 8. Retornar dados do convite
        var resultado = new
        {
            convite.IdConvite,
            convite.Email,
            convite.Token,
            Workspace = workspace.NomeWorkspace,
            ExpiresAt = convite.TokenExpiresAt,
            UsuarioExistente = usuarioExistente != null
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Aceita um convite e cria o vínculo do usuário com o workspace
    /// </summary>
    public async Task<RespostaProcessamento> AceitarConviteAsync(string token, string? nome = null, string? cpf = null)
    {
        // 1. Validar token
        if (string.IsNullOrWhiteSpace(token))
        {
            AddErroProcessamento("Token é obrigatório.");
            return RetornaProcessamento();
        }

        // 2. Buscar convite
        var convite = await _uow.Convites.ObterPorToken(token);
        if (convite == null)
        {
            AddErroProcessamento("Convite não encontrado ou já foi utilizado.");
            return RetornaProcessamento();
        }

        // 3. Validar status do convite
        if (convite.StatusConvite != StatusConvite.Pendente)
        {
            AddErroProcessamento($"Este convite já foi {convite.StatusConvite.ToString().ToLower()}.");
            return RetornaProcessamento();
        }

        // 4. Validar expiração
        if (convite.TokenExpiresAt < DateTimeOffset.UtcNow)
        {
            convite.StatusConvite = StatusConvite.Expirado;
            _uow.Convites.Atualizar(convite);
            await _uow.CommitAsync();
            
            AddErroProcessamento("Este convite expirou.");
            return RetornaProcessamento();
        }

        // 5. Verificar se usuário já existe
        var usuario = await _uow.Usuarios.ObterPorEmail(convite.Email);
        
        if (usuario == null)
        {
            // 5.1. Novo usuário - validar dados obrigatórios
            if (string.IsNullOrWhiteSpace(nome))
            {
                AddErroProcessamento("Nome é obrigatório para novos usuários.");
                return RetornaProcessamento();
            }

            if (string.IsNullOrWhiteSpace(cpf))
            {
                AddErroProcessamento("CPF é obrigatório para novos usuários.");
                return RetornaProcessamento();
            }

            // 5.2. Criar novo usuário
            usuario = new Usuario(nome, convite.Email, cpf);
            _uow.Usuarios.Adicionar(usuario);
        }
        else
        {
            // 5.3. Usuário existente - verificar se já está no workspace
            var vinculoExiste = await _uow.UsuariosWorkspace.ObterVinculo(usuario.IdUsuario, convite.IdWorkspace);
            if (vinculoExiste != null)
            {
                AddErroProcessamento("Você já faz parte deste workspace.");
                return RetornaProcessamento();
            }
        }

        // 6. Criar vínculo usuário-workspace
        var usuarioWorkspace = new UsuarioWorkspace
        {
            IdUsuario = usuario.IdUsuario,
            IdWorkspace = convite.IdWorkspace,
            IndAdmin = false, // Convidados não são admin por padrão
            IndPadrao = false, // Não é workspace padrão
            IndAtivo = true,
            StatusVinculo = StatusVinculo.Ativo,
            DataCriacao = DateTime.UtcNow,
            Perfis =
            [
                new UsuarioWorkspacePerfil
                {
                    IdPerfil = convite.IdPerfil, // Usa apenas o ID para evitar inserção duplicada
                    DataAtribuicao = DateTime.UtcNow
                }
            ]
        };
        _uow.UsuariosWorkspace.Adicionar(usuarioWorkspace);

        // 7. Atualizar convite
        convite.StatusConvite = StatusConvite.Aceito;
        convite.IsUsed = true;
        convite.UsedAt = DateTime.UtcNow;
        _uow.Convites.Atualizar(convite);

        // 8. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao aceitar convite. Tente novamente.");
            return RetornaProcessamento();
        }

        // 9. Retornar resultado
        var resultado = new
        {
            usuario.IdUsuario,
            Nome = usuario.NomeUsuario,
            usuario.Email,
            Workspace = new
            {
                convite.Workspace.IdWorkspace,
                Nome = convite.Workspace.NomeWorkspace,
                convite.Workspace.Slug
            },
            Perfil = new
            {
                convite.Perfil.IdPerfil,
                Titulo = convite.Perfil.TituloPerfil
            },
            NovoUsuario = string.IsNullOrWhiteSpace(cpf) == false
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Recusa um convite
    /// </summary>
    public async Task<RespostaProcessamento> RecusarConviteAsync(string token)
    {
        // 1. Validar token
        if (string.IsNullOrWhiteSpace(token))
        {
            AddErroProcessamento("Token é obrigatório.");
            return RetornaProcessamento();
        }

        // 2. Buscar convite
        var convite = await _uow.Convites.ObterPorToken(token);
        if (convite == null)
        {
            AddErroProcessamento("Convite não encontrado ou já foi utilizado.");
            return RetornaProcessamento();
        }

        // 3. Validar status
        if (convite.StatusConvite != StatusConvite.Pendente)
        {
            AddErroProcessamento($"Este convite já foi {convite.StatusConvite.ToString().ToLower()}.");
            return RetornaProcessamento();
        }

        // 4. Atualizar status
        convite.StatusConvite = StatusConvite.Revogado;
        convite.IsUsed = true;
        convite.UsedAt = DateTime.UtcNow;
        _uow.Convites.Atualizar(convite);

        // 5. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao recusar convite. Tente novamente.");
            return RetornaProcessamento();
        }

        // 6. Retornar confirmação
        var resultado = new
        {
            Mensagem = "Convite recusado com sucesso.",
            convite.Email,
            Workspace = convite.Workspace.NomeWorkspace
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Lista todos os convites pendentes de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> ListarConvitesPendentesAsync(Guid idWorkspace)
    {
        // 1. Validar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 2. Buscar convites pendentes
        var convites = await _uow.Convites.ObterConvitesPendentesDoWorkspace(idWorkspace);

        // 3. Mapear para DTO
        var resultado = convites.Select(c => new
        {
            c.IdConvite,
            c.Email,
            c.Token,
            Perfil = new
            {
                c.Perfil.IdPerfil,
                Titulo = c.Perfil.TituloPerfil
            },
            CriadoEm = c.TokenCreatedAt,
            ExpiraEm = c.TokenExpiresAt,
            Expirado = c.TokenExpiresAt < DateTimeOffset.UtcNow
        }).ToList();

        AdicionaRetorno(new
        {
            Workspace = workspace.NomeWorkspace,
            TotalConvites = resultado.Count,
            Convites = resultado
        });

        return RetornaProcessamento();
    }

    /// <summary>
    /// Expira convites antigos (job automático)
    /// </summary>
    /// TODO: Criar job para executar este método periodicamente
    public async Task<int> ExpirarConvitesAntigosAsync()
    {
        // 1. Buscar convites expirados
        var convitesExpirados = await _uow.Convites.ObterConvitesExpirados();

        if (convitesExpirados.Count == 0)
            return 0;

        // 2. Atualizar status
        foreach (var convite in convitesExpirados)
        {
            convite.StatusConvite = StatusConvite.Expirado;
            _uow.Convites.Atualizar(convite);
        }

        // 3. Commit
        await _uow.CommitAsync();

        return convitesExpirados.Count;
    }

    #region Métodos Privados

    /// <summary>
    /// Gera um token único para convite
    /// </summary>
    private static string GerarTokenConvite()
    {
        // Gera um token seguro de 64 caracteres
        var guid1 = Guid.NewGuid().ToString("N");
        var guid2 = Guid.NewGuid().ToString("N");
        var timestamp = DateTime.UtcNow.Ticks.ToString("X");
        
        return $"{guid1}{guid2}{timestamp}"[..64]; // 64 caracteres
    }

    #endregion
}

