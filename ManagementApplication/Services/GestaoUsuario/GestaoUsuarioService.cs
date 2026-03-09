using DomainObjects.Enums;
using ManagementDomain.Entities.Invite;
using ManagementDomain.Entities.Organization;
using ManagementInfrastructure.Repositories;
using MicroserviceCore.Respostas;
using MicroserviceCore.Services;

namespace ManagementApplication.Services.GestaoUsuario;

/// <summary>
/// Interface para serviços relacionados à gestão de usuários em workspaces
/// </summary>
public interface IGestaoUsuarioService
{
    /// <summary>
    /// Adiciona um usuário existente ao workspace via convite com token
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="email">Email do usuário</param>
    /// <param name="idPerfil">ID do perfil a ser atribuído</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> ConvidarUsuarioAsync(Guid idWorkspace, string email, Guid idPerfil, Guid idUsuarioSolicitante);

    /// <summary>
    /// Remove um usuário do workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idUsuario">ID do usuário a ser removido</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> RemoverUsuarioDoWorkspaceAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante);

    /// <summary>
    /// Altera o perfil de um usuário no workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idUsuario">ID do usuário</param>
    /// <param name="novoIdPerfil">ID do novo perfil</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> AlterarPerfilUsuarioAsync(Guid idWorkspace, Guid idUsuario, Guid novoIdPerfil, Guid idUsuarioSolicitante);

    /// <summary>
    /// Promove um usuário a administrador do workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idUsuario">ID do usuário a ser promovido</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> PromoverAdminAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante);

    /// <summary>
    /// Rebaixa um administrador a usuário comum
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idUsuario">ID do usuário a ser rebaixado</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> RebaixarAdminAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante);

    /// <summary>
    /// Transfere a propriedade do workspace para outro usuário
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idNovoProprietario">ID do novo proprietário</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser proprietário atual)</param>
    Task<RespostaProcessamento> TransferirPropriedadeAsync(Guid idWorkspace, Guid idNovoProprietario, Guid idUsuarioSolicitante);

    /// <summary>
    /// Lista todos os usuários de um workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    Task<RespostaProcessamento> ListarUsuariosDoWorkspaceAsync(Guid idWorkspace);

    /// <summary>
    /// Suspende o acesso de um usuário ao workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idUsuario">ID do usuário a ser suspenso</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> SuspenderUsuarioAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante);

    /// <summary>
    /// Reativa o acesso de um usuário suspenso
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idUsuario">ID do usuário a ser reativado</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> ReativarUsuarioAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante);
}

/// <summary>
/// Service para gerenciamento de usuários em workspaces
/// </summary>
public class GestaoUsuarioService(IManagementUnitOfWork uow) : BaseContextService, IGestaoUsuarioService
{
    private readonly IManagementUnitOfWork _uow = uow;

    /// <summary>
    /// Adiciona um usuário existente ao workspace via convite com token
    /// </summary>
    public async Task<RespostaProcessamento> ConvidarUsuarioAsync(
        Guid idWorkspace,
        string email,
        Guid idPerfil,
        Guid idUsuarioSolicitante)
    {
        // 1. Validações básicas
        if (string.IsNullOrWhiteSpace(email))
        {
            AddErroProcessamento("Email é obrigatório.");
            return RetornaProcessamento();
        }

        // 2. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem convidar usuários.");
            return RetornaProcessamento();
        }

        // 3. Validar se workspace existe
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 4. Validar se perfil existe e pertence ao workspace
        var perfilPertence = await _uow.Perfis.PerfilPertenceAoWorkspace(idPerfil, idWorkspace);
        if (!perfilPertence)
        {
            AddErroProcessamento("Perfil não encontrado ou não pertence a este workspace.");
            return RetornaProcessamento();
        }

        // 5. Verificar se já existe convite pendente
        var convitePendenteExiste = await _uow.Convites.ExisteConvitePendente(email, idWorkspace);
        if (convitePendenteExiste)
        {
            AddErroProcessamento("Já existe um convite pendente para este email neste workspace.");
            return RetornaProcessamento();
        }

        // 6. Verificar se o email já está cadastrado
        var usuarioExistente = await _uow.Usuarios.ObterPorEmail(email);
        if (usuarioExistente != null)
        {
            // 6.1. Verificar se usuário aceita convites
            if (!usuarioExistente.IndAceitaConvite)
            {
                AddErroProcessamento("Este usuário não aceita convites para outros workspaces.");
                return RetornaProcessamento();
            }

            // 6.2. Verificar se usuário já está no workspace
            var vinculoExiste = await _uow.UsuariosWorkspace.ObterVinculo(usuarioExistente.IdUsuario, idWorkspace);
            if (vinculoExiste != null)
            {
                AddErroProcessamento("Este usuário já faz parte deste workspace.");
                return RetornaProcessamento();
            }
        }

        // 7. Criar convite com token
        var convite = new ConviteUsuarioWorkspace
        {
            IdConvite = Guid.NewGuid(),
            IdWorkspace = idWorkspace,
            IdPerfil = idPerfil,
            Email = email,
            Token = GerarTokenConvite(),
            StatusConvite = StatusConvite.Pendente,
            TokenCreatedAt = DateTime.UtcNow,
            TokenExpiresAt = DateTimeOffset.UtcNow.AddDays(7),
            IsUsed = false
        };
        _uow.Convites.Adicionar(convite);

        // 8. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao criar convite. Tente novamente.");
            return RetornaProcessamento();
        }

        // 9. Retornar dados do convite
        var resultado = new
        {
            convite.IdConvite,
            convite.Email,
            convite.Token,
            Workspace = workspace.NomeWorkspace,
            ExpiresAt = convite.TokenExpiresAt,
            UsuarioExistente = usuarioExistente != null,
            Mensagem = "Convite criado com sucesso. O token deve ser enviado ao usuário por email."
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Remove um usuário do workspace
    /// </summary>
    public async Task<RespostaProcessamento> RemoverUsuarioDoWorkspaceAsync(
        Guid idWorkspace,
        Guid idUsuario,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem remover usuários.");
            return RetornaProcessamento();
        }

        // 2. Buscar vínculo do usuário
        var vinculo = await _uow.UsuariosWorkspace.ObterVinculo(idUsuario, idWorkspace);
        if (vinculo == null)
        {
            AddErroProcessamento("Usuário não encontrado neste workspace.");
            return RetornaProcessamento();
        }

        // 3. Validar se o usuário não é admin (admins não podem ser removidos)
        if (vinculo.IndAdmin)
        {
            AddErroProcessamento("Usuários administradores não podem ser removidos. Rebaixe o usuário antes de removê-lo.");
            return RetornaProcessamento();
        }

        // 4. Validar se não está tentando remover a si mesmo
        if (idUsuario == idUsuarioSolicitante)
        {
            AddErroProcessamento("Você não pode remover a si mesmo do workspace.");
            return RetornaProcessamento();
        }

        // 5. Marcar vínculo como inativo ao invés de remover
        vinculo.IndAtivo = false;
        vinculo.StatusVinculo = StatusVinculo.Inativo;
        _uow.UsuariosWorkspace.Atualizar(vinculo);

        // 6. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao remover usuário. Tente novamente.");
            return RetornaProcessamento();
        }

        // 7. Retornar confirmação
        var resultado = new
        {
            Mensagem = "Usuário removido do workspace com sucesso.",
            IdUsuario = idUsuario,
            NomeUsuario = vinculo.Usuario?.NomeUsuario
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Altera o perfil de um usuário no workspace
    /// </summary>
    public async Task<RespostaProcessamento> AlterarPerfilUsuarioAsync(
        Guid idWorkspace,
        Guid idUsuario,
        Guid novoIdPerfil,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem alterar perfis de usuários.");
            return RetornaProcessamento();
        }

        // 2. Buscar vínculo do usuário PRIMEIRO (sem tracking - apenas para validar)
        var vinculoBase = await _uow.UsuariosWorkspace.ObterVinculo(idUsuario, idWorkspace);
        if (vinculoBase == null)
        {
            AddErroProcessamento("Usuário não encontrado neste workspace.");
            return RetornaProcessamento();
        }

        // 3. Buscar COM TRACKING para edição
        var vinculo = await _uow.UsuariosWorkspace.ObterComPerfisParaEdicao(vinculoBase.IdUsuarioWorkspace);
        if (vinculo == null)
        {
            AddErroProcessamento("Erro ao carregar dados do usuário.");
            return RetornaProcessamento();
        }

        // 4. Validar se perfil existe e pertence ao workspace
        var perfilPertence = await _uow.Perfis.PerfilPertenceAoWorkspace(novoIdPerfil, idWorkspace);
        if (!perfilPertence)
        {
            AddErroProcessamento("Perfil não encontrado ou não pertence a este workspace.");
            return RetornaProcessamento();
        }

        // 5. Buscar novo perfil
        var novoPerfil = await _uow.Perfis.ObterPorId(novoIdPerfil);
        if (novoPerfil == null)
        {
            AddErroProcessamento("Perfil não encontrado.");
            return RetornaProcessamento();
        }

        // 6. Remover perfis atuais (EF rastreia automaticamente)
        vinculo.Perfis.Clear();

        // 7. Adicionar novo perfil (EF rastreia automaticamente)
        vinculo.Perfis.Add(new UsuarioWorkspacePerfil
        {
            IdUsuarioWorkspace = vinculo.IdUsuarioWorkspace,
            IdPerfil = novoIdPerfil,
            DataAtribuicao = DateTime.UtcNow
        });

        // NÃO precisa chamar Atualizar() - EF já está rastreando!

        // 8. Commit com try-catch para capturar exceções
        try
        {
            var sucesso = await _uow.CommitAsync();
            if (!sucesso)
            {
                AddErroProcessamento("Erro ao alterar perfil. Tente novamente.");
                return RetornaProcessamento();
            }
        }
        catch (Exception ex)
        {
            AddErroProcessamento($"Erro ao salvar alterações: {ex.Message}");
            return RetornaProcessamento();
        }

        // 9. Retornar resultado
        var resultado = new
        {
            Mensagem = "Perfil alterado com sucesso.",
            IdUsuario = idUsuario,
            NomeUsuario = vinculoBase.Usuario?.NomeUsuario ?? "N/A",
            NovoPerfil = new
            {
                novoPerfil.IdPerfil,
                Titulo = novoPerfil.TituloPerfil
            }
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Promove um usuário a administrador do workspace
    /// </summary>
    public async Task<RespostaProcessamento> PromoverAdminAsync(
        Guid idWorkspace,
        Guid idUsuario,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem promover outros usuários.");
            return RetornaProcessamento();
        }

        // 2. Buscar vínculo do usuário
        var vinculo = await _uow.UsuariosWorkspace.ObterVinculo(idUsuario, idWorkspace);
        if (vinculo == null)
        {
            AddErroProcessamento("Usuário não encontrado neste workspace.");
            return RetornaProcessamento();
        }

        // 3. Verificar se já é admin
        if (vinculo.IndAdmin)
        {
            AddErroProcessamento("Este usuário já é administrador.");
            return RetornaProcessamento();
        }

        // 4. Promover a admin
        vinculo.IndAdmin = true;
        _uow.UsuariosWorkspace.Atualizar(vinculo);

        // 5. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao promover usuário. Tente novamente.");
            return RetornaProcessamento();
        }

        // 6. Retornar resultado
        var resultado = new
        {
            Mensagem = "Usuário promovido a administrador com sucesso.",
            IdUsuario = idUsuario,
            vinculo.Usuario?.NomeUsuario
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Rebaixa um administrador a usuário comum
    /// </summary>
    public async Task<RespostaProcessamento> RebaixarAdminAsync(
        Guid idWorkspace,
        Guid idUsuario,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem rebaixar outros usuários.");
            return RetornaProcessamento();
        }

        // 2. Buscar vínculo do usuário
        var vinculo = await _uow.UsuariosWorkspace.ObterVinculo(idUsuario, idWorkspace);
        if (vinculo == null)
        {
            AddErroProcessamento("Usuário não encontrado neste workspace.");
            return RetornaProcessamento();
        }

        // 3. Verificar se é admin
        if (!vinculo.IndAdmin)
        {
            AddErroProcessamento("Este usuário não é administrador.");
            return RetornaProcessamento();
        }

        // 4. Validar se não está tentando rebaixar a si mesmo
        if (idUsuario == idUsuarioSolicitante)
        {
            AddErroProcessamento("Você não pode rebaixar a si mesmo.");
            return RetornaProcessamento();
        }

        // 5. Verificar se não é o único admin
        var admins = await _uow.UsuariosWorkspace.ObterVinculosAtivosDoWorkspace(idWorkspace);
        var totalAdmins = admins.Count(v => v.IndAdmin);

        if (totalAdmins <= 1)
        {
            AddErroProcessamento("Não é possível rebaixar o único administrador do workspace.");
            return RetornaProcessamento();
        }

        // 6. Rebaixar de admin
        vinculo.IndAdmin = false;
        _uow.UsuariosWorkspace.Atualizar(vinculo);

        // 7. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao rebaixar usuário. Tente novamente.");
            return RetornaProcessamento();
        }

        // 8. Retornar resultado
        var resultado = new
        {
            Mensagem = "Usuário rebaixado de administrador com sucesso.",
            IdUsuario = idUsuario,
            vinculo.Usuario?.NomeUsuario
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Transfere a propriedade do workspace para outro usuário
    /// </summary>
    public async Task<RespostaProcessamento> TransferirPropriedadeAsync(
        Guid idWorkspace,
        Guid idNovoProprietario,
        Guid idUsuarioSolicitante)
    {
        // 1. Buscar vínculo do solicitante
        var vinculoSolicitante = await _uow.UsuariosWorkspace.ObterVinculo(idUsuarioSolicitante, idWorkspace);
        if (vinculoSolicitante == null)
        {
            AddErroProcessamento("Você não faz parte deste workspace.");
            return RetornaProcessamento();
        }

        // 2. Validar se solicitante é o proprietário atual (IndPadrao = true e IndAdmin = true)
        if (!vinculoSolicitante.IndAdmin)
        {
            AddErroProcessamento("Apenas o proprietário pode transferir a propriedade do workspace.");
            return RetornaProcessamento();
        }

        // 3. Buscar vínculo do novo proprietário
        var vinculoNovoProprietario = await _uow.UsuariosWorkspace.ObterVinculo(idNovoProprietario, idWorkspace);
        if (vinculoNovoProprietario == null)
        {
            AddErroProcessamento("O novo proprietário não faz parte deste workspace.");
            return RetornaProcessamento();
        }

        // 4. Validar se não está tentando transferir para si mesmo
        if (idNovoProprietario == idUsuarioSolicitante)
        {
            AddErroProcessamento("Você já é o proprietário deste workspace.");
            return RetornaProcessamento();
        }

        // 5. Promover novo proprietário a admin (se ainda não for)
        if (!vinculoNovoProprietario.IndAdmin)
        {
            vinculoNovoProprietario.IndAdmin = true;
        }

        // 6. Manter o solicitante como admin, mas não mais como padrão
        vinculoSolicitante.IndPadrao = false;
        vinculoNovoProprietario.IndPadrao = true;

        _uow.UsuariosWorkspace.Atualizar(vinculoSolicitante);
        _uow.UsuariosWorkspace.Atualizar(vinculoNovoProprietario);

        // 7. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao transferir propriedade. Tente novamente.");
            return RetornaProcessamento();
        }

        // 8. Retornar resultado
        var resultado = new
        {
            Mensagem = "Propriedade transferida com sucesso.",
            NovoProprietario = new
            {
                IdUsuario = idNovoProprietario,
                Nome = vinculoNovoProprietario.Usuario?.NomeUsuario
            },
            ProprietarioAnterior = new
            {
                IdUsuario = idUsuarioSolicitante,
                Nome = vinculoSolicitante.Usuario?.NomeUsuario
            }
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Lista todos os usuários de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> ListarUsuariosDoWorkspaceAsync(Guid idWorkspace)
    {
        // 1. Validar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 2. Buscar usuários ativos
        var vinculos = await _uow.UsuariosWorkspace.ObterVinculosAtivosDoWorkspace(idWorkspace);

        // 3. Mapear para DTO
        var resultado = vinculos.Select(v => new
        {
            v.IdUsuario,
            Nome = v.Usuario?.NomeUsuario,
            v.Usuario?.Email,
            v.IndAdmin,
            v.IndPadrao,
            v.StatusVinculo,
            v.DataCriacao
        }).ToList();

        AdicionaRetorno(new
        {
            Workspace = new
            {
                workspace.IdWorkspace,
                Nome = workspace.NomeWorkspace
            },
            TotalUsuarios = resultado.Count,
            Usuarios = resultado
        });

        return RetornaProcessamento();
    }

    /// <summary>
    /// Suspende o acesso de um usuário ao workspace
    /// </summary>
    public async Task<RespostaProcessamento> SuspenderUsuarioAsync(
        Guid idWorkspace,
        Guid idUsuario,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem suspender usuários.");
            return RetornaProcessamento();
        }

        // 2. Buscar vínculo do usuário
        var vinculo = await _uow.UsuariosWorkspace.ObterVinculo(idUsuario, idWorkspace);
        if (vinculo == null)
        {
            AddErroProcessamento("Usuário não encontrado neste workspace.");
            return RetornaProcessamento();
        }

        // 3. Validar se não é admin (admins não podem ser suspensos)
        if (vinculo.IndAdmin)
        {
            AddErroProcessamento("Administradores não podem ser suspensos.");
            return RetornaProcessamento();
        }

        // 4. Verificar se já está suspenso
        if (vinculo.StatusVinculo == StatusVinculo.Suspenso)
        {
            AddErroProcessamento("Este usuário já está suspenso.");
            return RetornaProcessamento();
        }

        // 5. Suspender usuário
        vinculo.StatusVinculo = StatusVinculo.Suspenso;
        vinculo.IndAtivo = false;
        _uow.UsuariosWorkspace.Atualizar(vinculo);

        // 6. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao suspender usuário. Tente novamente.");
            return RetornaProcessamento();
        }

        // 7. Retornar resultado
        var resultado = new
        {
            Mensagem = "Usuário suspenso com sucesso.",
            IdUsuario = idUsuario,
            vinculo.Usuario?.NomeUsuario
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Reativa o acesso de um usuário suspenso
    /// </summary>
    public async Task<RespostaProcessamento> ReativarUsuarioAsync(
        Guid idWorkspace,
        Guid idUsuario,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem reativar usuários.");
            return RetornaProcessamento();
        }

        // 2. Buscar vínculo do usuário
        var vinculo = await _uow.UsuariosWorkspace.ObterVinculo(idUsuario, idWorkspace);
        if (vinculo == null)
        {
            AddErroProcessamento("Usuário não encontrado neste workspace.");
            return RetornaProcessamento();
        }

        // 3. Verificar se está suspenso
        if (vinculo.StatusVinculo != StatusVinculo.Suspenso)
        {
            AddErroProcessamento("Este usuário não está suspenso.");
            return RetornaProcessamento();
        }

        // 4. Reativar usuário
        vinculo.StatusVinculo = StatusVinculo.Ativo;
        vinculo.IndAtivo = true;
        _uow.UsuariosWorkspace.Atualizar(vinculo);

        // 5. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao reativar usuário. Tente novamente.");
            return RetornaProcessamento();
        }

        // 6. Retornar resultado
        var resultado = new
        {
            Mensagem = "Usuário reativado com sucesso.",
            IdUsuario = idUsuario,
            vinculo.Usuario?.NomeUsuario
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    #region Métodos Privados

    /// <summary>
    /// Gera um token único para convite
    /// </summary>
    private static string GerarTokenConvite()
    {
        var guid1 = Guid.NewGuid().ToString("N");
        var guid2 = Guid.NewGuid().ToString("N");
        var timestamp = DateTime.UtcNow.Ticks.ToString("X");

        return $"{guid1}{guid2}{timestamp}"[..64];
    }

    #endregion
}

