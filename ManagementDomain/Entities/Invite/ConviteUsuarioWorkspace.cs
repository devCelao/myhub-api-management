using DomainObjects.Enums;
using ManagementDomain.Entities.Organization;
using ManagementDomain.Entities.Profile;

namespace ManagementDomain.Entities.Invite;

public class ConviteUsuarioWorkspace
{
    public Guid IdConvite { get; set; }
    public Guid IdWorkspace { get; set; }
    public Guid IdPerfil { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public StatusConvite StatusConvite { get; set; } = StatusConvite.Pendente;
    public DateTime TokenCreatedAt { get; set; } = DateTime.UtcNow;
    public DateTimeOffset TokenExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime? UsedAt { get; set; }

    // Relacionamentos
    public virtual Workspace Workspace { get; set; } = null!;
    public virtual Perfil Perfil { get; set; } = null!;
}