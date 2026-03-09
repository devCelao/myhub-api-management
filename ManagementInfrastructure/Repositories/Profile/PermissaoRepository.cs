using ManagementDomain.Entities.Profile;
using ManagementInfrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ManagementInfrastructure.Repositories.Profile;
/// <summary>
/// Repositório para operações relacionadas a permissões
/// </summary>
public interface IPermissaoRepository
{
    /// <summary>
    /// Adiciona uma nova permissão
    /// </summary>
    void Adicionar(Permissao permissao);

    /// <summary>
    /// Obtém uma permissão por ID
    /// </summary>
    Task<Permissao?> ObterPorId(Guid idPermissao);

    /// <summary>
    /// Obtém uma permissão por nome
    /// </summary>
    Task<Permissao?> ObterPorNome(string nomePermissao);

    /// <summary>
    /// Obtém todas as permissões
    /// </summary>
    Task<List<Permissao>> ObterTodas();

    /// <summary>
    /// Obtém permissões de um perfil
    /// </summary>
    Task<List<Permissao>> ObterPermissoesDoPerfil(Guid idPerfil);

    /// <summary>
    /// Obtém permissões de um usuário em um workspace
    /// </summary>
    Task<List<Permissao>> ObterPermissoesDoUsuarioNoWorkspace(Guid idUsuario, Guid idWorkspace);

    /// <summary>
    /// Verifica se um usuário tem uma permissão específica em um workspace
    /// </summary>
    Task<bool> UsuarioTemPermissao(Guid idUsuario, Guid idWorkspace, string nomePermissao);
}
public class PermissaoRepository(ManagementContext context) : IPermissaoRepository
{
    private readonly ManagementContext _context = context;

    public void Adicionar(Permissao permissao)
        => _context.Permissoes.Add(permissao);

    public async Task<Permissao?> ObterPorId(Guid idPermissao)
        => await _context.Permissoes
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPermissao == idPermissao);

    public async Task<Permissao?> ObterPorNome(string nomePermissao)
        => await _context.Permissoes
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.NomePermissao == nomePermissao);

    public async Task<List<Permissao>> ObterTodas()
        => await _context.Permissoes
            .AsNoTracking()
            .OrderBy(p => p.NomePermissao)
            .ToListAsync();

    public async Task<List<Permissao>> ObterPermissoesDoPerfil(Guid idPerfil)
        => await _context.PerfisPermissoes
            .AsNoTracking()
            .Where(pp => pp.IdPerfil == idPerfil)
            .Include(pp => pp.Permissao)
            .Select(pp => pp.Permissao)
            .ToListAsync();

    public async Task<List<Permissao>> ObterPermissoesDoUsuarioNoWorkspace(Guid idUsuario, Guid idWorkspace)
        => await _context.UsuariosWorkspace
            .AsNoTracking()
            .Where(uw => uw.IdUsuario == idUsuario && uw.IdWorkspace == idWorkspace && uw.IndAtivo)
            .SelectMany(uw => uw.Perfis)
            .SelectMany(uwp => uwp.Perfil.PerfilPermissao)
            .Select(pp => pp.Permissao)
            .Distinct()
            .ToListAsync();

    public async Task<bool> UsuarioTemPermissao(Guid idUsuario, Guid idWorkspace, string nomePermissao)
        => await _context.UsuariosWorkspace
            .AsNoTracking()
            .Where(uw => uw.IdUsuario == idUsuario && uw.IdWorkspace == idWorkspace && uw.IndAtivo)
            .SelectMany(uw => uw.Perfis)
            .SelectMany(uwp => uwp.Perfil.PerfilPermissao)
            .AnyAsync(pp => pp.Permissao.NomePermissao == nomePermissao);
}

