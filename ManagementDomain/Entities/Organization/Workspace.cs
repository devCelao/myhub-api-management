using DomainObjects.Enums;
using ManagementDomain.Entities.Invite;
using ManagementDomain.Entities.Profile;
using ManagementDomain.Entities.Subscription;

namespace ManagementDomain.Entities.Organization;

public class Workspace
{
    public Guid IdWorkspace { get; set; }
    public Guid? IdWorkspacePai { get; set; }
    public string NomeWorkspace { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Dominio { get; set; }
    public TipoPlano Plano { get; set; } = TipoPlano.Free;
    public int LimiteFiliais { get; set; } = 0;
    public bool IndAtivo { get; set; } = true;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Navigation Properties - Hierarquia
    public virtual Workspace? WorkspaceMatriz { get; set; }
    public virtual ICollection<Workspace> WorkspaceFiliais { get; set; } = [];

    // Relacionamentos
    public virtual ICollection<UsuarioWorkspace> Usuarios { get; set; } = [];
    public virtual ICollection<Perfil> Perfis { get; set; } = [];
    public virtual ICollection<ConviteUsuarioWorkspace> Convites { get; set; } = [];
    public virtual Assinatura Assinatura { get; set; } = null!;
}