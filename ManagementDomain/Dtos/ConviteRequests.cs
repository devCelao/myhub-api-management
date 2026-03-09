using System.ComponentModel.DataAnnotations;

namespace ManagementDomain.Dtos;

/// <summary>
/// Request para criar um convite
/// </summary>
public class CriarConviteRequest
{
    [Required(ErrorMessage = "IdWorkspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "IdPerfil é obrigatório")]
    public Guid IdPerfil { get; set; }
}

/// <summary>
/// Request para aceitar um convite
/// </summary>
public class AceitarConviteRequest
{
    [Required(ErrorMessage = "Token é obrigatório")]
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Nome do usuário (obrigatório se for novo usuário)
    /// </summary>
    public string? Nome { get; set; }

    /// <summary>
    /// CPF do usuário (obrigatório se for novo usuário)
    /// </summary>
    public string? Cpf { get; set; }
}

/// <summary>
/// Request para recusar um convite
/// </summary>
public class RecusarConviteRequest
{
    [Required(ErrorMessage = "Token é obrigatório")]
    public string Token { get; set; } = string.Empty;
}

/// <summary>
/// Request simplificado para novo cadastro (Fase 1)
/// </summary>
public class NovoCadastroSimplificadoRequest
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(255, MinimumLength = 3, ErrorMessage = "Nome deve ter entre 3 e 255 caracteres")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "CPF é obrigatório")]
    [StringLength(14, MinimumLength = 11, ErrorMessage = "CPF inválido")]
    public string Cpf { get; set; } = string.Empty;
}

