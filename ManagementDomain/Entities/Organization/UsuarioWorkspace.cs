using DomainObjects.Enums;
using ManagementDomain.Entities.Identity;

namespace ManagementDomain.Entities.Organization;

public class UsuarioWorkspace
{
    public UsuarioWorkspace() { } // EF
    public Guid IdUsuarioWorkspace { get; set; } = Guid.NewGuid();
    public Guid IdWorkspace { get; set; }
    public Guid IdUsuario { get; set; }
    public StatusVinculo StatusVinculo { get; set; } = StatusVinculo.Ativo;
    public bool IndPadrao { get; set; } = false;
    public bool IndAtivo { get; set; } = true;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public bool IndAdmin { get; set; }

    // Navigation Properties
    public virtual Usuario Usuario { get; set; } = null!;
    public virtual Workspace Workspace { get; set; } = null!;
    public virtual ICollection<UsuarioWorkspacePerfil> Perfis { get; set; } = [];
}