using ManagementDomain.Entities.Organization;
using ManagementInfrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ManagementInfrastructure.Repositories.Organization;
/// <summary>
/// Reposit�rio para opera��es relacionadas ao v�nculo usu�rio-workspace
/// </summary>
public interface IUsuarioWorkspaceRepository
{
    /// <summary>
    /// Adiciona um novo v�nculo usu�rio-workspace
    /// </summary>
    void Adicionar(UsuarioWorkspace usuarioWorkspace);

    /// <summary>
    /// Atualiza um v�nculo existente
    /// </summary>
    void Atualizar(UsuarioWorkspace usuarioWorkspace);

    /// <summary>
    /// Obt�m um v�nculo por ID
    /// </summary>
    Task<UsuarioWorkspace?> ObterPorId(Guid idUsuarioWorkspace);

    /// <summary>
    /// Obt�m v�nculo de um usu�rio em um workspace espec�fico
    /// </summary>
    Task<UsuarioWorkspace?> ObterVinculo(Guid idUsuario, Guid idWorkspace);

    /// <summary>
    /// Obt�m todos os v�nculos ativos de um usu�rio
    /// </summary>
    Task<List<UsuarioWorkspace>> ObterVinculosAtivosDoUsuario(Guid idUsuario);

    /// <summary>
    /// Obt�m todos os v�nculos ativos de um workspace
    /// </summary>
    Task<List<UsuarioWorkspace>> ObterVinculosAtivosDoWorkspace(Guid idWorkspace);

    /// <summary>
    /// Obt�m o workspace padr�o de um usu�rio
    /// </summary>
    Task<UsuarioWorkspace?> ObterWorkspacePadrao(Guid idUsuario);

    /// <summary>
    /// Verifica se um usu�rio � admin de um workspace
    /// </summary>
    Task<bool> UsuarioEhAdmin(Guid idUsuario, Guid idWorkspace);

    /// <summary>
    /// Obt�m v�nculo com perfis carregados
    /// </summary>
    Task<UsuarioWorkspace?> ObterComPerfis(Guid idUsuarioWorkspace);

    /// <summary>
    /// Obt�m v�nculo com perfis carregados COM TRACKING para edi��o
    /// </summary>
    Task<UsuarioWorkspace?> ObterComPerfisParaEdicao(Guid idUsuarioWorkspace);

    /// <summary>
    /// Obt�m todos os v�nculos de um usu�rio (ativos e inativos)
    /// </summary>
    Task<List<UsuarioWorkspace>> ObterVinculosDoUsuario(Guid idUsuario);
}
public class UsuarioWorkspaceRepository(ManagementContext context) : IUsuarioWorkspaceRepository
{
    private readonly ManagementContext _context = context;

    public void Adicionar(UsuarioWorkspace usuarioWorkspace)
        => _context.UsuariosWorkspace.Add(usuarioWorkspace);

    public void Atualizar(UsuarioWorkspace usuarioWorkspace)
        => _context.UsuariosWorkspace.Update(usuarioWorkspace);

    public async Task<UsuarioWorkspace?> ObterPorId(Guid idUsuarioWorkspace)
        => await _context.UsuariosWorkspace
            .AsNoTracking()
            .FirstOrDefaultAsync(uw => uw.IdUsuarioWorkspace == idUsuarioWorkspace);

    public async Task<UsuarioWorkspace?> ObterVinculo(Guid idUsuario, Guid idWorkspace)
        => await _context.UsuariosWorkspace
            .AsNoTracking()
            .FirstOrDefaultAsync(uw => uw.IdUsuario == idUsuario && uw.IdWorkspace == idWorkspace);

    public async Task<List<UsuarioWorkspace>> ObterVinculosAtivosDoUsuario(Guid idUsuario)
        => await _context.UsuariosWorkspace
            .AsNoTracking()
            .Where(uw => uw.IdUsuario == idUsuario && uw.IndAtivo)
            .Include(uw => uw.Workspace)
            .ToListAsync();

    public async Task<List<UsuarioWorkspace>> ObterVinculosAtivosDoWorkspace(Guid idWorkspace)
        => await _context.UsuariosWorkspace
            .AsNoTracking()
            .Where(uw => uw.IdWorkspace == idWorkspace && uw.IndAtivo)
            .Include(uw => uw.Usuario)
            .ToListAsync();

    public async Task<UsuarioWorkspace?> ObterWorkspacePadrao(Guid idUsuario)
        => await _context.UsuariosWorkspace
            .AsNoTracking()
            .Include(uw => uw.Workspace)
            .FirstOrDefaultAsync(uw => uw.IdUsuario == idUsuario && uw.IndPadrao && uw.IndAtivo);

    public async Task<bool> UsuarioEhAdmin(Guid idUsuario, Guid idWorkspace)
        => await _context.UsuariosWorkspace
            .AsNoTracking()
            .AnyAsync(uw => uw.IdUsuario == idUsuario 
                && uw.IdWorkspace == idWorkspace 
                && uw.IndAdmin 
                && uw.IndAtivo);

    public async Task<UsuarioWorkspace?> ObterComPerfis(Guid idUsuarioWorkspace)
        => await _context.UsuariosWorkspace
            .AsNoTracking()
            .Include(uw => uw.Perfis)
                .ThenInclude(uwp => uwp.Perfil)
                    .ThenInclude(p => p.PerfilPermissao)
                        .ThenInclude(pp => pp.Permissao)
            .FirstOrDefaultAsync(uw => uw.IdUsuarioWorkspace == idUsuarioWorkspace);

    public async Task<UsuarioWorkspace?> ObterComPerfisParaEdicao(Guid idUsuarioWorkspace)
        => await _context.UsuariosWorkspace
            // SEM AsNoTracking() - permite tracking para edição
            .Include(uw => uw.Perfis)
            .Include(uw => uw.Usuario)
            .FirstOrDefaultAsync(uw => uw.IdUsuarioWorkspace == idUsuarioWorkspace);

    public async Task<List<UsuarioWorkspace>> ObterVinculosDoUsuario(Guid idUsuario)
        => await _context.UsuariosWorkspace
            .AsNoTracking()
            .Where(uw => uw.IdUsuario == idUsuario)
            .Include(uw => uw.Workspace)
            .ToListAsync();
}

