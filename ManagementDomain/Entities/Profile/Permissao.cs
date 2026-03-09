namespace ManagementDomain.Entities.Profile;

public class Permissao
{
    public Guid IdPermissao { get; set; }
    public string NomePermissao { get; set; } = string.Empty;
    public string? Descricao { get; set; }

    // Relacionamentos
    public virtual ICollection<PerfilPermissao> PerfilPermissao { get; set; } = [];
}