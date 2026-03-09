using DomainObjects.Data;
using ManagementInfrastructure.Context;
using ManagementInfrastructure.Repositories.Identity;
using ManagementInfrastructure.Repositories.Invite;
using ManagementInfrastructure.Repositories.Organization;
using ManagementInfrastructure.Repositories.Profile;
using ManagementInfrastructure.Repositories.Subscription;

namespace ManagementInfrastructure.Repositories;
/// <summary>
/// Unit of Work agregador que fornece acesso a todos os repositórios especializados
/// </summary>
public interface IManagementUnitOfWork
{
    IUnitOfWork UnitOfWork { get; }

    // Repositórios especializados
    IUsuarioRepository Usuarios { get; }
    ITokenAtivacaoRepository TokensAtivacao { get; }
    IWorkspaceRepository Workspaces { get; }
    IUsuarioWorkspaceRepository UsuariosWorkspace { get; }
    IPerfilRepository Perfis { get; }
    IPermissaoRepository Permissoes { get; }
    IConviteRepository Convites { get; }
    IAssinaturaRepository Assinaturas { get; }
    ITokenConfirmaAcaoRepository TokensConfirmaAcao { get; }

    /// <summary>
    /// Confirma todas as mudanças no banco de dados
    /// </summary>
    Task<bool> CommitAsync();
}
/// <summary>
/// Implementação do Unit of Work que agrega todos os repositórios especializados
/// </summary>
public class ManagementUnitOfWork(ManagementContext context) : IManagementUnitOfWork
{
    private readonly ManagementContext _context = context;

    // Lazy initialization dos repositórios
    private IUsuarioRepository? _usuarios;
    private ITokenAtivacaoRepository? _tokensAtivacao;
    private IWorkspaceRepository? _workspaces;
    private IUsuarioWorkspaceRepository? _usuariosWorkspace;
    private IPerfilRepository? _perfis;
    private IPermissaoRepository? _permissoes;
    private IConviteRepository? _convites;
    private IAssinaturaRepository? _assinaturas;
    private ITokenConfirmaAcaoRepository? _tokensConfirmaAcao;

    public IUnitOfWork UnitOfWork => _context;

    public IUsuarioRepository Usuarios
        => _usuarios ??= new UsuarioRepository(_context);
    
    public ITokenAtivacaoRepository TokensAtivacao
        => _tokensAtivacao ??= new TokenAtivacaoRepository(_context);

    public IWorkspaceRepository Workspaces
        => _workspaces ??= new WorkspaceRepository(_context);

    public IUsuarioWorkspaceRepository UsuariosWorkspace
        => _usuariosWorkspace ??= new UsuarioWorkspaceRepository(_context);

    public IPerfilRepository Perfis
        => _perfis ??= new PerfilRepository(_context);

    public IPermissaoRepository Permissoes
        => _permissoes ??= new PermissaoRepository(_context);

    public IConviteRepository Convites
        => _convites ??= new ConviteRepository(_context);

    public IAssinaturaRepository Assinaturas
        => _assinaturas ??= new AssinaturaRepository(_context);

    public ITokenConfirmaAcaoRepository TokensConfirmaAcao
        => _tokensConfirmaAcao ??= new TokenConfirmaAcaoRepository(_context);

    public async Task<bool> CommitAsync()
        => await UnitOfWork.Commit();
}

