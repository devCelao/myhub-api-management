using DomainObjects.Enums;

namespace ManagementDomain.Entities.Organization;

public class TokenConfirmaAcao
{
    public Guid IdToken { get; set; }
    public Guid IdWorkspace { get; set; }
    public Guid IdUsuario { get; set; }
    public TipoAcaoWorkspace TipoAcao { get; set; }
    public string Token { get; set; } = string.Empty;
    public string DadosAcao { get; set; } = string.Empty; // JSON
    public DateTime DataCriacao { get; set; }
    public DateTime DataExpiracao { get; set; }
    public bool IsUsado { get; set; }
    public DateTime? UsadoEm { get; set; }
    
    // Navigation
    public virtual Workspace Workspace { get; set; } = null!;
}