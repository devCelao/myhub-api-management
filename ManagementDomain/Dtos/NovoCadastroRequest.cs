using System.ComponentModel.DataAnnotations;

namespace ManagementDomain.Dtos;

/// <summary>
/// Request para novo cadastro de usuário com workspace pessoal
/// </summary>
public class NovoCadastroRequest
{
    /// <summary>
    /// Nome completo do usuário
    /// </summary>
    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Nome deve ter entre 3 e 200 caracteres")]
    public string Nome { get; set; } = default!;

    /// <summary>
    /// Email do usuário (será usado como identificador único)
    /// </summary>
    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    [StringLength(256, ErrorMessage = "Email deve ter no máximo 256 caracteres")]
    public string Email { get; set; } = default!;

    /// <summary>
    /// CPF do usuário (opcional, mas recomendado)
    /// </summary>
    [StringLength(14, ErrorMessage = "CPF deve ter no máximo 14 caracteres")]
    public string Cpf { get; set; } = default!;
}

