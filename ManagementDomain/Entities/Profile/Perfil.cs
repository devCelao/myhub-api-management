using ManagementDomain.Entities.Invite;
using ManagementDomain.Entities.Organization;

namespace ManagementDomain.Entities.Profile;

public class Perfil
{
    public Perfil() { } // EF
    
    public Guid IdPerfil { get; set; } = Guid.NewGuid();
    public Guid IdWorkspace { get; set; } // FK
    public string TituloPerfil { get; set; } = default!;
    public string? Descricao { get; set; }
    public int Posicao { get; set; } = 0;
    public string? Cor { get; set; }
    public bool Destacavel { get; set; } = false;

    // Navigation Properties
    public virtual ICollection<PerfilPermissao> PerfilPermissao { get; set; } = [];
    public virtual Workspace Workspace { get; set; } = default!;
    public virtual ICollection<UsuarioWorkspacePerfil> Usuarios { get; set; } = [];
    public virtual ICollection<ConviteUsuarioWorkspace> Convites { get; set; } = [];
}
