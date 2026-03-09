using ManagementApplication.Services.Integrations;
using ManagementDomain.Entities.Identity;
using ManagementInfrastructure.Repositories;
using MicroserviceCore.Respostas;
using MicroserviceCore.Services;

namespace ManagementApplication.Services.Identity;

/// <summary>
/// Interface para serviços de ativação de conta
/// </summary>
public interface IAtivacaoContaService
{
    /// <summary>
    /// Ativa a conta do usuário usando o token
    /// </summary>
    Task<RespostaProcessamento> AtivarContaAsync(string token, string? ipOrigem = null);
    
    /// <summary>
    /// Reenvia token de ativação para um email
    /// </summary>
    Task<RespostaProcessamento> ReenviarTokenAtivacaoAsync(string email);
    
    /// <summary>
    /// Verifica se uma conta está ativada
    /// </summary>
    Task<RespostaProcessamento> VerificarStatusAtivacaoAsync(string email);
}

/// <summary>
/// Service para gerenciamento de ativação de contas
/// </summary>
public class AtivacaoContaService(IManagementUnitOfWork uow, ISendEmail evento) : BaseContextService, IAtivacaoContaService
{
    private readonly IManagementUnitOfWork _uow = uow;
    private readonly ISendEmail _evento = evento;

    /// <summary>
    /// Ativa a conta do usuário usando o token
    /// </summary>
    public async Task<RespostaProcessamento> AtivarContaAsync(string token, string? ipOrigem = null)
    {
        // 1. Validar token
        if (string.IsNullOrWhiteSpace(token))
        {
            AddErroProcessamento("Token inválido.");
            return RetornaProcessamento();
        }
        
        // 2. Buscar token no banco (com Usuario incluído)
        var tokenAtivacao = await _uow.TokensAtivacao.ObterPorToken(token);
        if (tokenAtivacao == null)
        {
            AddErroProcessamento("Token não encontrado ou inválido.");
            return RetornaProcessamento();
        }
        
        // 3. Registrar tentativa (proteção brute force)
        tokenAtivacao.RegistrarTentativa();
        _uow.TokensAtivacao.Atualizar(tokenAtivacao);
        
        // 4. Validar se token está válido
        if (!tokenAtivacao.EstaValido())
        {
            await _uow.CommitAsync();
            
            if (tokenAtivacao.IsUsado)
                AddErroProcessamento("Este token já foi utilizado.");
            else if (DateTime.UtcNow > tokenAtivacao.DataExpiracao)
                AddErroProcessamento("Token expirado. Solicite um novo token.");
            else if (tokenAtivacao.TentativasValidacao >= 5)
                AddErroProcessamento("Muitas tentativas de validação. Solicite um novo token.");
            
            return RetornaProcessamento();
        }
        
        // 5. Verificar se conta já está ativada
        if (tokenAtivacao.Usuario.ContaAtivada)
        {
            AddErroProcessamento("Esta conta já está ativada.");
            return RetornaProcessamento();
        }
        
        // 6. Ativar conta
        tokenAtivacao.Usuario.AtivarConta();
        tokenAtivacao.MarcarComoUsado();
        tokenAtivacao.IpOrigem = ipOrigem;
        
        _uow.Usuarios.Atualizar(tokenAtivacao.Usuario);
        _uow.TokensAtivacao.Atualizar(tokenAtivacao);
        
        // 7. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao ativar conta. Tente novamente.");
            return RetornaProcessamento();
        }
        
        // 8. Retornar sucesso
        var resultado = new
        {
            Mensagem = "Conta ativada com sucesso!",
            tokenAtivacao.IdUsuario,
            tokenAtivacao.Usuario.Email,
            tokenAtivacao.Usuario.DataAtivacao
        };
        
        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Reenvia token de ativação para um email
    /// </summary>
    public async Task<RespostaProcessamento> ReenviarTokenAtivacaoAsync(string email)
    {
        // 1. Buscar usuário por email
        var usuario = await _uow.Usuarios.ObterPorEmail(email);
        if (usuario == null)
        {
            AddErroProcessamento("Email não encontrado.");
            return RetornaProcessamento();
        }
        
        // 2. Verificar se já está ativado
        if (usuario.ContaAtivada)
        {
            AddErroProcessamento("Esta conta já está ativada.");
            return RetornaProcessamento();
        }
        
        // 3. Invalidar tokens antigos
        await _uow.TokensAtivacao.InvalidarTokensAntigos(usuario.IdUsuario);
        
        // 4. Gerar novo token
        var novoToken = GerarTokenAtivacao(usuario.IdUsuario);
        _uow.TokensAtivacao.Adicionar(novoToken);
        
        // 5. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao gerar novo token. Tente novamente.");
            return RetornaProcessamento();
        }
        
        // 6. Enviar email
        await _evento.EmitirEmailAtivacao(usuario.IdUsuario, email, usuario.NomeUsuario!, novoToken.Token);
        
        // 7. Retornar sucesso
        var resultado = new
        {
            Mensagem = "Novo token de ativação enviado para seu email.",
            Email = email
        };
        
        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Verifica se uma conta está ativada
    /// </summary>
    public async Task<RespostaProcessamento> VerificarStatusAtivacaoAsync(string email)
    {
        var usuario = await _uow.Usuarios.ObterPorEmail(email);
        if (usuario == null)
        {
            AddErroProcessamento("Email não encontrado.");
            return RetornaProcessamento();
        }
        
        var resultado = new
        {
            Email = email,
            usuario.ContaAtivada,
            usuario.DataAtivacao,
            Mensagem = usuario.ContaAtivada 
                ? "Conta ativada" 
                : "Conta pendente de ativação. Verifique seu email."
        };
        
        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    #region Métodos Privados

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



