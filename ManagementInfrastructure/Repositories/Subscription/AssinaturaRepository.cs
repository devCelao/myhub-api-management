using ManagementDomain.Entities.Subscription;
using ManagementInfrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ManagementInfrastructure.Repositories.Subscription;
/// <summary>
/// Reposit�rio para opera��es relacionadas a assinaturas
/// </summary>
public interface IAssinaturaRepository
{
    /// <summary>
    /// Adiciona uma nova assinatura
    /// </summary>
    void Adicionar(Assinatura assinatura);

    /// <summary>
    /// Atualiza uma assinatura existente
    /// </summary>
    void Atualizar(Assinatura assinatura);

    /// <summary>
    /// Obt�m uma assinatura por ID
    /// </summary>
    Task<Assinatura?> ObterPorId(Guid idAssinatura);

    /// <summary>
    /// Obt�m a assinatura ativa de um workspace
    /// </summary>
    Task<Assinatura?> ObterAssinaturaAtivaDoWorkspace(Guid idWorkspace);

    /// <summary>
    /// Obt�m todas as assinaturas de um workspace (hist�rico)
    /// </summary>
    Task<List<Assinatura>> ObterHistoricoDoWorkspace(Guid idWorkspace);

    /// <summary>
    /// Obt�m assinaturas ativas por plano
    /// </summary>
    Task<List<Assinatura>> ObterAssinaturasPorPlano(string codPlano);

    /// <summary>
    /// Obt�m assinaturas que est�o pr�ximas do vencimento
    /// </summary>
    Task<List<Assinatura>> ObterAssinaturasProximasDoVencimento(int diasAntecedencia);

    /// <summary>
    /// Obt�m a assinatura de um workspace (ativa ou n�o)
    /// </summary>
    Task<Assinatura?> ObterPorWorkspace(Guid idWorkspace);
}
public class AssinaturaRepository(ManagementContext context) : IAssinaturaRepository
{
    private readonly ManagementContext _context = context;

    public void Adicionar(Assinatura assinatura)
        => _context.Assinaturas.Add(assinatura);

    public void Atualizar(Assinatura assinatura)
        => _context.Assinaturas.Update(assinatura);

    public async Task<Assinatura?> ObterPorId(Guid idAssinatura)
        => await _context.Assinaturas
            .AsNoTracking()
            .Include(a => a.Workspace)
            .FirstOrDefaultAsync(a => a.IdAssinatura == idAssinatura);

    public async Task<Assinatura?> ObterAssinaturaAtivaDoWorkspace(Guid idWorkspace)
        => await _context.Assinaturas
            .AsNoTracking()
            .Include(a => a.Workspace)
            .FirstOrDefaultAsync(a => a.IdWorkspace == idWorkspace && a.IndAssinaturaAtiva);

    public async Task<List<Assinatura>> ObterHistoricoDoWorkspace(Guid idWorkspace)
        => await _context.Assinaturas
            .AsNoTracking()
            .Where(a => a.IdWorkspace == idWorkspace)
            .OrderByDescending(a => a.DataInicio)
            .ToListAsync();

    public async Task<List<Assinatura>> ObterAssinaturasPorPlano(string codPlano)
        => await _context.Assinaturas
            .AsNoTracking()
            .Where(a => a.CodPlano == codPlano && a.IndAssinaturaAtiva)
            .Include(a => a.Workspace)
            .ToListAsync();

    public async Task<List<Assinatura>> ObterAssinaturasProximasDoVencimento(int diasAntecedencia)
    {
        var dataLimite = DateTime.UtcNow.AddDays(diasAntecedencia);
        
        return await _context.Assinaturas
            .AsNoTracking()
            .Where(a => a.IndAssinaturaAtiva 
                && a.DataFim.HasValue 
                && a.DataFim.Value <= dataLimite 
                && a.DataFim.Value >= DateTime.UtcNow)
            .Include(a => a.Workspace)
            .OrderBy(a => a.DataFim)
            .ToListAsync();
    }

    public async Task<Assinatura?> ObterPorWorkspace(Guid idWorkspace)
        => await _context.Assinaturas
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdWorkspace == idWorkspace);
}

