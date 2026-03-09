using ManagementDomain.Entities.Profile;
using ManagementInfrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ManagementInfrastructure.Repositories.Profile;
/// <summary>
/// Repositório para operações relacionadas a perfis
/// </summary>
public interface IPerfilRepository
{
    /// <summary>
    /// Adiciona um novo perfil
    /// </summary>
    void Adicionar(Perfil perfil);

    /// <summary>
    /// Atualiza um perfil existente
    /// </summary>
    void Atualizar(Perfil perfil);

    /// <summary>
    /// Remove um perfil
    /// </summary>
    void Remover(Perfil perfil);

    /// <summary>
    /// Obtém um perfil por ID
    /// </summary>
    Task<Perfil?> ObterPorId(Guid idPerfil);

    /// <summary>
    /// Obtém todos os perfis de um workspace
    /// </summary>
    Task<List<Perfil>> ObterPerfisDoWorkspace(Guid idWorkspace);

    /// <summary>
    /// Obtém perfil com permissões carregadas
    /// </summary>
    Task<Perfil?> ObterComPermissoes(Guid idPerfil);

    /// <summary>
    /// Verifica se um perfil pertence a um workspace
    /// </summary>
    Task<bool> PerfilPertenceAoWorkspace(Guid idPerfil, Guid idWorkspace);

    /// <summary>
    /// Verifica se já existe um perfil com o mesmo título no workspace
    /// </summary>
    Task<bool> TituloJaExisteNoWorkspace(string titulo, Guid idWorkspace, Guid? idPerfilExcluir = null);
}
public class PerfilRepository(ManagementContext context) : IPerfilRepository
{
    private readonly ManagementContext _context = context;

    public void Adicionar(Perfil perfil)
        => _context.Perfis.Add(perfil);

    public void Atualizar(Perfil perfil)
        => _context.Perfis.Update(perfil);

    public void Remover(Perfil perfil)
        => _context.Perfis.Remove(perfil);

    public async Task<Perfil?> ObterPorId(Guid idPerfil)
        => await _context.Perfis
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPerfil == idPerfil);

    public async Task<List<Perfil>> ObterPerfisDoWorkspace(Guid idWorkspace)
        => await _context.Perfis
            .AsNoTracking()
            .Where(p => p.IdWorkspace == idWorkspace)
            .OrderBy(p => p.Posicao)
            .ToListAsync();

    public async Task<Perfil?> ObterComPermissoes(Guid idPerfil)
        => await _context.Perfis
            .AsNoTracking()
            .Include(p => p.PerfilPermissao)
                .ThenInclude(pp => pp.Permissao)
            .FirstOrDefaultAsync(p => p.IdPerfil == idPerfil);

    public async Task<bool> PerfilPertenceAoWorkspace(Guid idPerfil, Guid idWorkspace)
        => await _context.Perfis
            .AsNoTracking()
            .AnyAsync(p => p.IdPerfil == idPerfil && p.IdWorkspace == idWorkspace);

    public async Task<bool> TituloJaExisteNoWorkspace(string titulo, Guid idWorkspace, Guid? idPerfilExcluir = null)
    {
        var query = _context.Perfis
            .AsNoTracking()
            .Where(p => p.TituloPerfil == titulo && p.IdWorkspace == idWorkspace);

        if (idPerfilExcluir.HasValue)
            query = query.Where(p => p.IdPerfil != idPerfilExcluir.Value);

        return await query.AnyAsync();
    }
}

