using ManagementDomain.Entities.Organization;
using ManagementInfrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ManagementInfrastructure.Repositories.Organization;

/// <summary>
/// Repositório para operações com tokens de confirmação de ações
/// </summary>
public interface ITokenConfirmaAcaoRepository
{
    /// <summary>
    /// Adiciona um novo token
    /// </summary>
    void Adicionar(TokenConfirmaAcao token);

    /// <summary>
    /// Atualiza um token existente
    /// </summary>
    void Atualizar(TokenConfirmaAcao token);

    /// <summary>
    /// Obtém token por string do token
    /// </summary>
    Task<TokenConfirmaAcao?> ObterPorToken(string token);

    /// <summary>
    /// Obtém token por ID
    /// </summary>
    Task<TokenConfirmaAcao?> ObterPorId(Guid idToken);

    /// <summary>
    /// Obtém tokens pendentes de um workspace
    /// </summary>
    Task<List<TokenConfirmaAcao>> ObterTokensPendentes(Guid idWorkspace);

    /// <summary>
    /// Obtém tokens pendentes de um usuário
    /// </summary>
    Task<List<TokenConfirmaAcao>> ObterTokensPendentesDoUsuario(Guid idUsuario);

    /// <summary>
    /// Valida se token existe, não foi usado e não expirou
    /// </summary>
    Task<bool> TokenValido(string token);

    /// <summary>
    /// Marca token como usado
    /// </summary>
    Task MarcarComoUsado(Guid idToken);

    /// <summary>
    /// Remove tokens expirados
    /// </summary>
    Task<int> RemoverTokensExpirados();

    /// <summary>
    /// Obtém token com workspace relacionado
    /// </summary>
    Task<TokenConfirmaAcao?> ObterComWorkspace(string token);
}

public class TokenConfirmaAcaoRepository(ManagementContext context) : ITokenConfirmaAcaoRepository
{
    private readonly ManagementContext _context = context;

    public void Adicionar(TokenConfirmaAcao token)
        => _context.TokensConfirmaAcao.Add(token);

    public void Atualizar(TokenConfirmaAcao token)
        => _context.TokensConfirmaAcao.Update(token);

    public async Task<TokenConfirmaAcao?> ObterPorToken(string token)
        => await _context.TokensConfirmaAcao
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Token == token);

    public async Task<TokenConfirmaAcao?> ObterPorId(Guid idToken)
        => await _context.TokensConfirmaAcao
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.IdToken == idToken);

    public async Task<List<TokenConfirmaAcao>> ObterTokensPendentes(Guid idWorkspace)
        => await _context.TokensConfirmaAcao
            .AsNoTracking()
            .Where(t => t.IdWorkspace == idWorkspace 
                && !t.IsUsado 
                && t.DataExpiracao > DateTime.UtcNow)
            .OrderByDescending(t => t.DataCriacao)
            .ToListAsync();

    public async Task<List<TokenConfirmaAcao>> ObterTokensPendentesDoUsuario(Guid idUsuario)
        => await _context.TokensConfirmaAcao
            .AsNoTracking()
            .Where(t => t.IdUsuario == idUsuario 
                && !t.IsUsado 
                && t.DataExpiracao > DateTime.UtcNow)
            .OrderByDescending(t => t.DataCriacao)
            .ToListAsync();

    public async Task<bool> TokenValido(string token)
        => await _context.TokensConfirmaAcao
            .AsNoTracking()
            .AnyAsync(t => t.Token == token 
                && !t.IsUsado 
                && t.DataExpiracao > DateTime.UtcNow);

    public async Task MarcarComoUsado(Guid idToken)
    {
        var token = await _context.TokensConfirmaAcao
            .FirstOrDefaultAsync(t => t.IdToken == idToken);

        if (token != null)
        {
            token.IsUsado = true;
            token.UsadoEm = DateTime.UtcNow;
            _context.TokensConfirmaAcao.Update(token);
        }
    }

    public async Task<int> RemoverTokensExpirados()
    {
        var tokensExpirados = await _context.TokensConfirmaAcao
            .Where(t => t.DataExpiracao < DateTime.UtcNow || t.IsUsado)
            .ToListAsync();

        _context.TokensConfirmaAcao.RemoveRange(tokensExpirados);
        return tokensExpirados.Count;
    }

    public async Task<TokenConfirmaAcao?> ObterComWorkspace(string token)
        => await _context.TokensConfirmaAcao
            .AsNoTracking()
            .Include(t => t.Workspace)
            .FirstOrDefaultAsync(t => t.Token == token);
}

