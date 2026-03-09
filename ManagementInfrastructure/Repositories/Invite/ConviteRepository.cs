using DomainObjects.Enums;
using ManagementDomain.Entities.Invite;
using ManagementInfrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ManagementInfrastructure.Repositories.Invite;
/// <summary>
/// Reposit�rio para opera��es relacionadas a convites
/// </summary>
public interface IConviteRepository
{
    /// <summary>
    /// Adiciona um novo convite
    /// </summary>
    void Adicionar(ConviteUsuarioWorkspace convite);

    /// <summary>
    /// Atualiza um convite existente
    /// </summary>
    void Atualizar(ConviteUsuarioWorkspace convite);

    /// <summary>
    /// Obt�m um convite por ID
    /// </summary>
    Task<ConviteUsuarioWorkspace?> ObterPorId(Guid idConvite);

    /// <summary>
    /// Obt�m um convite por token
    /// </summary>
    Task<ConviteUsuarioWorkspace?> ObterPorToken(string token);

    /// <summary>
    /// Obt�m convites pendentes de um workspace
    /// </summary>
    Task<List<ConviteUsuarioWorkspace>> ObterConvitesPendentesDoWorkspace(Guid idWorkspace);

    /// <summary>
    /// Obt�m convites de um email
    /// </summary>
    Task<List<ConviteUsuarioWorkspace>> ObterConvitesDoEmail(string email);

    /// <summary>
    /// Verifica se j� existe convite pendente para um email em um workspace
    /// </summary>
    Task<bool> ExisteConvitePendente(string email, Guid idWorkspace);

    /// <summary>
    /// Obt�m convites expirados
    /// </summary>
    Task<List<ConviteUsuarioWorkspace>> ObterConvitesExpirados();
}
public class ConviteRepository(ManagementContext context) : IConviteRepository
{
    private readonly ManagementContext _context = context;

    public void Adicionar(ConviteUsuarioWorkspace convite)
        => _context.ConvitesUsuarioWorkspace.Add(convite);

    public void Atualizar(ConviteUsuarioWorkspace convite)
    {
        // Anexa apenas o convite sem rastrear entidades relacionadas
        _context.Entry(convite).State = EntityState.Modified;
        
        // Garante que Workspace e Perfil não sejam modificados
        if (convite.Workspace != null)
            _context.Entry(convite.Workspace).State = EntityState.Unchanged;
        
        if (convite.Perfil != null)
            _context.Entry(convite.Perfil).State = EntityState.Unchanged;
    }

    public async Task<ConviteUsuarioWorkspace?> ObterPorId(Guid idConvite)
        => await _context.ConvitesUsuarioWorkspace
            .AsNoTracking()
            .Include(c => c.Workspace)
            .Include(c => c.Perfil)
            .FirstOrDefaultAsync(c => c.IdConvite == idConvite);

    public async Task<ConviteUsuarioWorkspace?> ObterPorToken(string token)
        => await _context.ConvitesUsuarioWorkspace
            .AsNoTracking()
            .Include(c => c.Workspace)
            .Include(c => c.Perfil)
            .FirstOrDefaultAsync(c => c.Token == token && !c.IsUsed);

    public async Task<List<ConviteUsuarioWorkspace>> ObterConvitesPendentesDoWorkspace(Guid idWorkspace)
        => await _context.ConvitesUsuarioWorkspace
            .AsNoTracking()
            .Where(c => c.IdWorkspace == idWorkspace 
                && c.StatusConvite == StatusConvite.Pendente 
                && !c.IsUsed)
            .Include(c => c.Perfil)
            .OrderByDescending(c => c.TokenCreatedAt)
            .ToListAsync();

    public async Task<List<ConviteUsuarioWorkspace>> ObterConvitesDoEmail(string email)
        => await _context.ConvitesUsuarioWorkspace
            .AsNoTracking()
            .Where(c => c.Email == email && !c.IsUsed)
            .Include(c => c.Workspace)
            .Include(c => c.Perfil)
            .OrderByDescending(c => c.TokenCreatedAt)
            .ToListAsync();

    public async Task<bool> ExisteConvitePendente(string email, Guid idWorkspace)
        => await _context.ConvitesUsuarioWorkspace
            .AsNoTracking()
            .AnyAsync(c => c.Email == email 
                && c.IdWorkspace == idWorkspace 
                && c.StatusConvite == StatusConvite.Pendente 
                && !c.IsUsed);

    public async Task<List<ConviteUsuarioWorkspace>> ObterConvitesExpirados()
        => await _context.ConvitesUsuarioWorkspace
            .AsNoTracking()
            .Where(c => c.TokenExpiresAt < DateTimeOffset.UtcNow 
                && c.StatusConvite == StatusConvite.Pendente 
                && !c.IsUsed)
            .ToListAsync();
}

