using ManagementDomain.Entities.Organization;
using ManagementInfrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ManagementInfrastructure.Repositories.Organization;
/// <summary>
/// Reposit�rio para opera��es relacionadas a workspaces
/// </summary>
public interface IWorkspaceRepository
{
    /// <summary>
    /// Adiciona um novo workspace
    /// </summary>
    void Adicionar(Workspace workspace);

    /// <summary>
    /// Atualiza um workspace existente
    /// </summary>
    void Atualizar(Workspace workspace);

    /// <summary>
    /// Obt�m um workspace por ID
    /// </summary>
    Task<Workspace?> ObterPorId(Guid idWorkspace);

    /// <summary>
    /// Obt�m um workspace por slug
    /// </summary>
    Task<Workspace?> ObterPorSlug(string slug);

    /// <summary>
    /// Obt�m workspaces de um usu�rio
    /// </summary>
    Task<List<Workspace>> ObterWorkspacesDoUsuario(Guid idUsuario);

    /// <summary>
    /// Verifica se um slug j� existe
    /// </summary>
    Task<bool> SlugJaExiste(string slug);

    /// <summary>
    /// Obt�m workspace com usu�rios
    /// </summary>
    Task<Workspace?> ObterComUsuarios(Guid idWorkspace);

    /// <summary>
    /// Verifica se j� existe um workspace com o nome especificado
    /// </summary>
    Task<bool> ExisteWorkspaceComNome(string nome);

    // ============================================
    // Métodos para Hierarquia de Workspaces
    // ============================================

    /// <summary>
    /// Obtém workspace com suas filiais
    /// </summary>
    Task<Workspace?> ObterComFiliais(Guid idWorkspace, bool incluirInativos = false);

    /// <summary>
    /// Obtém todas as filiais de um workspace
    /// </summary>
    Task<List<Workspace>> ObterFiliais(Guid idWorkspaceMatriz, bool incluirInativos = false);

    /// <summary>
    /// Conta quantas filiais ativas um workspace possui
    /// </summary>
    Task<int> ContarFiliaisAtivas(Guid idWorkspaceMatriz);

    /// <summary>
    /// Verifica se um workspace é filial de outro
    /// </summary>
    Task<bool> IsFilialDe(Guid idWorkspaceFilial, Guid idWorkspaceMatriz);

    /// <summary>
    /// Obtém o workspace matriz de uma filial
    /// </summary>
    Task<Workspace?> ObterWorkspaceMatriz(Guid idWorkspaceFilial);

    /// <summary>
    /// Obtém hierarquia completa (matriz + filiais)
    /// </summary>
    Task<(Workspace? Matriz, List<Workspace> Filiais)> ObterHierarquiaCompleta(Guid idWorkspace, bool incluirInativos = false);

    /// <summary>
    /// Verifica se workspace pode adicionar mais filiais
    /// </summary>
    Task<bool> PodeAdicionarFilial(Guid idWorkspaceMatriz);

    /// <summary>
    /// Obtém workspace com matriz e filiais
    /// </summary>
    Task<Workspace?> ObterComHierarquia(Guid idWorkspace);
}
public class WorkspaceRepository(ManagementContext context) : IWorkspaceRepository
{
    private readonly ManagementContext _context = context;

    public void Adicionar(Workspace workspace)
        => _context.Workspaces.Add(workspace);

    public void Atualizar(Workspace workspace)
        => _context.Workspaces.Update(workspace);

    public async Task<Workspace?> ObterPorId(Guid idWorkspace)
        => await _context.Workspaces
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.IdWorkspace == idWorkspace);

    public async Task<Workspace?> ObterPorSlug(string slug)
        => await _context.Workspaces
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Slug == slug);

    public async Task<List<Workspace>> ObterWorkspacesDoUsuario(Guid idUsuario)
        => await _context.UsuariosWorkspace
            .AsNoTracking()
            .Where(uw => uw.IdUsuario == idUsuario && uw.IndAtivo)
            .Include(uw => uw.Workspace)
            .Select(uw => uw.Workspace)
            .ToListAsync();

    public async Task<bool> SlugJaExiste(string slug)
        => await _context.Workspaces
            .AsNoTracking()
            .AnyAsync(w => w.Slug == slug);

    public async Task<Workspace?> ObterComUsuarios(Guid idWorkspace)
        => await _context.Workspaces
            .AsNoTracking()
            .Include(w => w.Usuarios)
                .ThenInclude(uw => uw.Usuario)
            .FirstOrDefaultAsync(w => w.IdWorkspace == idWorkspace);

    public async Task<bool> ExisteWorkspaceComNome(string nome)
        => await _context.Workspaces
            .AsNoTracking()
            .AnyAsync(w => w.NomeWorkspace.ToLower() == nome.ToLower());

    // ============================================
    // Implementação - Hierarquia de Workspaces
    // ============================================

    public async Task<Workspace?> ObterComFiliais(Guid idWorkspace, bool incluirInativos = false)
    {
        var query = _context.Workspaces.AsNoTracking();

        if (incluirInativos)
        {
            query = query.Include(w => w.WorkspaceFiliais);
        }
        else
        {
            query = query.Include(w => w.WorkspaceFiliais.Where(f => f.IndAtivo));
        }

        return await query.FirstOrDefaultAsync(w => w.IdWorkspace == idWorkspace);
    }

    public async Task<List<Workspace>> ObterFiliais(Guid idWorkspaceMatriz, bool incluirInativos = false)
    {
        var query = _context.Workspaces
            .AsNoTracking()
            .Where(w => w.IdWorkspacePai == idWorkspaceMatriz);

        if (!incluirInativos)
        {
            query = query.Where(w => w.IndAtivo);
        }

        return await query.OrderBy(w => w.NomeWorkspace).ToListAsync();
    }

    public async Task<int> ContarFiliaisAtivas(Guid idWorkspaceMatriz)
        => await _context.Workspaces
            .AsNoTracking()
            .CountAsync(w => w.IdWorkspacePai == idWorkspaceMatriz && w.IndAtivo);

    public async Task<bool> IsFilialDe(Guid idWorkspaceFilial, Guid idWorkspaceMatriz)
        => await _context.Workspaces
            .AsNoTracking()
            .AnyAsync(w => w.IdWorkspace == idWorkspaceFilial && w.IdWorkspacePai == idWorkspaceMatriz);

    public async Task<Workspace?> ObterWorkspaceMatriz(Guid idWorkspaceFilial)
    {
        var filial = await _context.Workspaces
            .AsNoTracking()
            .Include(w => w.WorkspaceMatriz)
            .FirstOrDefaultAsync(w => w.IdWorkspace == idWorkspaceFilial);

        return filial?.WorkspaceMatriz;
    }

    public async Task<(Workspace? Matriz, List<Workspace> Filiais)> ObterHierarquiaCompleta(Guid idWorkspace, bool incluirInativos = false)
    {
        var workspace = await _context.Workspaces
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.IdWorkspace == idWorkspace);

        if (workspace == null)
            return (null, new List<Workspace>());

        // Se for filial, busca a matriz
        var idMatriz = workspace.IdWorkspacePai ?? idWorkspace;

        var matriz = await _context.Workspaces
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.IdWorkspace == idMatriz);

        var filiais = await ObterFiliais(idMatriz, incluirInativos);

        return (matriz, filiais);
    }

    public async Task<bool> PodeAdicionarFilial(Guid idWorkspaceMatriz)
    {
        var workspace = await _context.Workspaces
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.IdWorkspace == idWorkspaceMatriz);

        if (workspace == null || workspace.LimiteFiliais == 0)
            return false;

        var filiaisAtivas = await ContarFiliaisAtivas(idWorkspaceMatriz);
        return filiaisAtivas < workspace.LimiteFiliais;
    }

    public async Task<Workspace?> ObterComHierarquia(Guid idWorkspace)
        => await _context.Workspaces
            .AsNoTracking()
            .Include(w => w.WorkspaceMatriz)
            .Include(w => w.WorkspaceFiliais.Where(f => f.IndAtivo))
            .FirstOrDefaultAsync(w => w.IdWorkspace == idWorkspace);
}

