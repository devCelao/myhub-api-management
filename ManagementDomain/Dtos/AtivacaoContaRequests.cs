using System.ComponentModel.DataAnnotations;

namespace ManagementDomain.Dtos;

/// <summary>
/// Request para ativar conta com token
/// </summary>
public class AtivarContaRequest
{
    [Required(ErrorMessage = "Token é obrigatório")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Token inválido")]
    public string Token { get; set; } = string.Empty;
    
    /// <summary>
    /// IP de origem (opcional, para auditoria)
    /// </summary>
    public string? IpOrigem { get; set; }
}

/// <summary>
/// Request para reenviar token de ativação
/// </summary>
public class ReenviarTokenAtivacaoRequest
{
    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    [StringLength(256, ErrorMessage = "Email deve ter no máximo 256 caracteres")]
    public string Email { get; set; } = string.Empty;
}

/// <summary>
/// Request para verificar status de ativação
/// </summary>
public class VerificarStatusAtivacaoRequest
{
    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; } = string.Empty;
}



