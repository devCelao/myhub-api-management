using ManagementDomain.Entities.Identity;
using ManagementInfrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ManagementInfrastructure.Repositories.Identity;

/// <summary>
/// Repositório para operações relacionadas a tokens de ativação de conta
/// </summary>
public interface ITokenAtivacaoRepository
{
    /// <summary>
    /// Adiciona um novo token de ativação
    /// </summary>
    void Adicionar(TokenAtivacaoConta token);
    
    /// <summary>
    /// Atualiza um token existente
    /// </summary>
    void Atualizar(TokenAtivacaoConta token);
    
    /// <summary>
    /// Obtém um token pelo valor do token
    /// </summary>
    Task<TokenAtivacaoConta?> ObterPorToken(string token);
    
    /// <summary>
    /// Obtém o último token válido de um usuário
    /// </summary>
    Task<TokenAtivacaoConta?> ObterUltimoTokenValido(Guid idUsuario);
    
    /// <summary>
    /// Invalida todos os tokens não utilizados de um usuário
    /// </summary>
    Task InvalidarTokensAntigos(Guid idUsuario);
}

public class TokenAtivacaoRepository(ManagementContext context) : ITokenAtivacaoRepository
{
    private readonly ManagementContext _context = context;
    
    public void Adicionar(TokenAtivacaoConta token)
        => _context.TokensAtivacaoConta.Add(token);
    
    public void Atualizar(TokenAtivacaoConta token)
        => _context.TokensAtivacaoConta.Update(token);
    
    public async Task<TokenAtivacaoConta?> ObterPorToken(string token)
        => await _context.TokensAtivacaoConta
            .Include(t => t.Usuario)
            .FirstOrDefaultAsync(t => t.Token == token);
    
    public async Task<TokenAtivacaoConta?> ObterUltimoTokenValido(Guid idUsuario)
        => await _context.TokensAtivacaoConta
            .Where(t => t.IdUsuario == idUsuario && !t.IsUsado && t.DataExpiracao > DateTime.UtcNow)
            .OrderByDescending(t => t.DataCriacao)
            .FirstOrDefaultAsync();
    
    public async Task InvalidarTokensAntigos(Guid idUsuario)
    {
        var tokensAntigos = await _context.TokensAtivacaoConta
            .Where(t => t.IdUsuario == idUsuario && !t.IsUsado)
            .ToListAsync();
        
        foreach (var token in tokensAntigos)
        {
            token.IsUsado = true;
            token.UsadoEm = DateTime.UtcNow;
        }
    }
}



