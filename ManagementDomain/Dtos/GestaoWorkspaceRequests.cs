using System.ComponentModel.DataAnnotations;
using DomainObjects.Enums;

namespace ManagementDomain.Dtos;

/// <summary>
/// Request para editar workspace
/// </summary>
public class EditarWorkspaceRequest
{
    [Required(ErrorMessage = "ID do workspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Nome deve ter entre 3 e 200 caracteres")]
    public string NovoNome { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Domínio deve ter no máximo 100 caracteres")]
    public string? NovoDominio { get; set; }

    [Required(ErrorMessage = "ID do usuário solicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Request para desativar workspace
/// </summary>
public class DesativarWorkspaceRequest
{
    [Required(ErrorMessage = "ID do workspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "ID do usuário solicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Request para reativar workspace
/// </summary>
public class ReativarWorkspaceRequest
{
    [Required(ErrorMessage = "ID do workspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "ID do usuário solicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Request para alterar plano do workspace
/// </summary>
public class AlterarPlanoWorkspaceRequest
{
    [Required(ErrorMessage = "ID do workspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "Novo plano é obrigatório")]
    public TipoPlano NovoPlano { get; set; }

    [Required(ErrorMessage = "ID do usuário solicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

