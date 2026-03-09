using ManagementDomain.Entities.Profile;

namespace ManagementDomain.Entities.Organization;

public class UsuarioWorkspacePerfil
{
    public Guid IdUsuarioWorkspace { get; set; }
    public Guid IdPerfil { get; set; }
    public DateTime DataAtribuicao { get; set; } = DateTime.UtcNow;

    // Relacionamentos
    public virtual UsuarioWorkspace UsuarioWorkspace { get; set; } = null!;
    public virtual Perfil Perfil { get; set; } = null!;
}