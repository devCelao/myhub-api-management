using DomainObjects.Enums;
using ManagementApplication.Services.Integrations;
using ManagementDomain.Entities.Identity;
using ManagementDomain.Entities.Organization;
using ManagementDomain.Entities.Profile;
using ManagementInfrastructure.Repositories;
using MicroserviceCore.Respostas;
using MicroserviceCore.Services;

namespace ManagementApplication.Services.Identity;
/// <summary>
/// Interface para serviços relacionados a usuários
/// </summary>
public interface IUsuarioService
{
    /// <summary>
    /// Cria um novo cadastro de usuário com workspace pessoal
    /// </summary>
    /// <param name="nome">Nome completo do usuário</param>
    /// <param name="email">Email do usuário (único no sistema)</param>
    /// <param name="cpf">CPF do usuário</param>
    /// <returns>Resposta com dados do usuário criado</returns>
    Task<RespostaProcessamento> NovoCadastroUsuarioAsync(string nome, string email, string cpf);
}

/// <summary>
/// Service para gerenciamento de usuários
/// </summary>
public class UsuarioService(IManagementUnitOfWork uow, ISendEmail evento) : BaseContextService, IUsuarioService
{
    private readonly IManagementUnitOfWork _uow = uow;
    private readonly ISendEmail _evento = evento;
    /// <summary>
    /// Cria um novo cadastro de usuário com workspace pessoal
    /// </summary>
    public async Task<RespostaProcessamento> NovoCadastroUsuarioAsync(string nome, string email, string cpf)
    {
        // 1. Validações básicas
        if (string.IsNullOrWhiteSpace(nome))
        {
            AddErroProcessamento("Nome é obrigatório.");
            return RetornaProcessamento();
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            AddErroProcessamento("Email é obrigatório.");
            return RetornaProcessamento();
        }

        if (string.IsNullOrWhiteSpace(cpf))
        {
            AddErroProcessamento("CPF é obrigatório.");
            return RetornaProcessamento();
        }

        // 2. Validar se email já existe
        var emailExiste = await _uow.Usuarios.EmailJaExiste(email);
        if (emailExiste)
        {
            AddErroProcessamento("Email já cadastrado no sistema.");
            return RetornaProcessamento();
        }

        // 3. Criar usuário
        var usuario = new Usuario(nome, email, cpf);
        _uow.Usuarios.Adicionar(usuario);

        // 4. Criar workspace pessoal
        var workspace = CriarWorkspacePessoal(nome);
        _uow.Workspaces.Adicionar(workspace);

        // 5. Criar perfil padrão "Proprietário"
        var perfilPadrao = CriarPerfilPadrao(workspace.IdWorkspace);
        _uow.Perfis.Adicionar(perfilPadrao);

        // 6. Criar vínculo usuário-workspace (como admin) com perfil já atribuído
        var usuarioWorkspace = new UsuarioWorkspace
        {
            IdUsuario = usuario.IdUsuario,
            IdWorkspace = workspace.IdWorkspace,
            IndAdmin = false,
            IndPadrao = true, // Primeiro workspace é sempre padrão
            IndAtivo = true,
            StatusVinculo = StatusVinculo.Ativo,
            DataCriacao = DateTime.UtcNow,
            Perfis =
            [
                new UsuarioWorkspacePerfil
                {
                    Perfil = perfilPadrao,
                    DataAtribuicao = DateTime.UtcNow
                }
            ]
        };
        _uow.UsuariosWorkspace.Adicionar(usuarioWorkspace);

        // 7. Gerar token de ativação
        var tokenAtivacao = GerarTokenAtivacao(usuario.IdUsuario);
        _uow.TokensAtivacao.Adicionar(tokenAtivacao);

        // 8. Commit no banco de dados
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao salvar dados. Tente novamente.");
            return RetornaProcessamento();
        }

        // 9. Enviar email de ativação (após commit bem-sucedido)
        await _evento.EmitirEmailAtivacao(usuario.IdUsuario, email, nome, tokenAtivacao.Token);

        // 10. Retornar dados do usuário criado
        var resultado = new
        {
            usuario.IdUsuario,
            Nome = usuario.NomeUsuario,
            usuario.Email,
            Workspace = new
            {
                workspace.IdWorkspace,
                Nome = workspace.NomeWorkspace,
                workspace.Slug,
                Plano = workspace.Plano.ToString()
            },
            Perfil = new
            {
                perfilPadrao.IdPerfil,
                Titulo = perfilPadrao.TituloPerfil
            },
            Mensagem = "Cadastro realizado com sucesso! Verifique seu email para ativar a conta."
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    #region Métodos Privados

    /// <summary>
    /// Cria um workspace pessoal para o usuário
    /// </summary>
    private static Workspace CriarWorkspacePessoal(string nomeUsuario)
    {
        var slug = GerarSlug(nomeUsuario);

        return new Workspace
        {
            IdWorkspace = Guid.NewGuid(),
            NomeWorkspace = $"Workspace de {nomeUsuario}",
            Slug = slug,
            Plano = TipoPlano.Free,
            IndAtivo = true,
            DataCriacao = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Cria o perfil padrão "Proprietário" com todas as permissões
    /// </summary>
    private static Perfil CriarPerfilPadrao(Guid idWorkspace)
    {
        return new Perfil
        {
            IdPerfil = Guid.NewGuid(),
            IdWorkspace = idWorkspace,
            TituloPerfil = "Proprietário",
            Descricao = "Perfil padrão com todas as permissões",
            Posicao = 1000, // Maior posição = mais poder
            Cor = "#FF5733", // Cor laranja/vermelha
            Destacavel = true
        };
    }

    /// <summary>
    /// Gera um slug único baseado no nome do usuário
    /// </summary>
    private static string GerarSlug(string nome)
    {
        // Remove acentos e caracteres especiais
        var slug = nome.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("ã", "a")
            .Replace("á", "a")
            .Replace("à", "a")
            .Replace("â", "a")
            .Replace("é", "e")
            .Replace("ê", "e")
            .Replace("í", "i")
            .Replace("ó", "o")
            .Replace("ô", "o")
            .Replace("õ", "o")
            .Replace("ú", "u")
            .Replace("ü", "u")
            .Replace("ç", "c");

        // Remove caracteres não alfanuméricos (exceto hífen)
        slug = new string(slug.Where(c => char.IsLetterOrDigit(c) || c == '-').ToArray());

        // Adiciona timestamp para garantir unicidade
        var timestamp = DateTime.UtcNow.Ticks.ToString()[^6..];
        return $"{slug}-{timestamp}";
    }

    /// <summary>
    /// Gera um token de ativação único e seguro
    /// </summary>
    private static TokenAtivacaoConta GerarTokenAtivacao(Guid idUsuario)
    {
        // Gera token criptograficamente seguro (256 bits)
        var tokenBytes = new byte[32];
        using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
        {
            rng.GetBytes(tokenBytes);
        }
        
        // Converte para Base64 URL-safe
        var token = Convert.ToBase64String(tokenBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", "");
        
        return new TokenAtivacaoConta
        {
            IdUsuario = idUsuario,
            Token = token,
            DataCriacao = DateTime.UtcNow,
            DataExpiracao = DateTime.UtcNow.AddHours(72), // 72 horas para ativar
            IsUsado = false,
            TentativasValidacao = 0
        };
    }
    #endregion
}

