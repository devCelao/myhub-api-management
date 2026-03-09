namespace ManagementDomain.Entities.Profile;

public class PerfilPermissao
{
    public PerfilPermissao() { } // EF 
    
    public Guid IdPerfil { get; set; }
    public Guid IdPermissao { get; set; }

    // Navigation Properties
    // Relacionamentos
    public virtual Perfil Perfil { get; set; } = null!;
    public virtual Permissao Permissao { get; set; } = null!;
}
