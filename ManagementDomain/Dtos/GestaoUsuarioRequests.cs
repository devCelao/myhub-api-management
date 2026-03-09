using System.ComponentModel.DataAnnotations;

namespace ManagementDomain.Dtos;

/// <summary>
/// Request para convidar um usuário para o workspace
/// </summary>
public class ConvidarUsuarioRequest
{
    [Required(ErrorMessage = "IdWorkspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "IdPerfil é obrigatório")]
    public Guid IdPerfil { get; set; }

    [Required(ErrorMessage = "IdUsuarioSolicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Request para remover um usuário do workspace
/// </summary>
public class RemoverUsuarioRequest
{
    [Required(ErrorMessage = "IdWorkspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "IdUsuario é obrigatório")]
    public Guid IdUsuario { get; set; }

    [Required(ErrorMessage = "IdUsuarioSolicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Request para alterar o perfil de um usuário
/// </summary>
public class AlterarPerfilUsuarioRequest
{
    [Required(ErrorMessage = "IdWorkspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "IdUsuario é obrigatório")]
    public Guid IdUsuario { get; set; }

    [Required(ErrorMessage = "NovoIdPerfil é obrigatório")]
    public Guid NovoIdPerfil { get; set; }

    [Required(ErrorMessage = "IdUsuarioSolicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Request para promover um usuário a admin
/// </summary>
public class PromoverAdminRequest
{
    [Required(ErrorMessage = "IdWorkspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "IdUsuario é obrigatório")]
    public Guid IdUsuario { get; set; }

    [Required(ErrorMessage = "IdUsuarioSolicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Request para rebaixar um admin
/// </summary>
public class RebaixarAdminRequest
{
    [Required(ErrorMessage = "IdWorkspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "IdUsuario é obrigatório")]
    public Guid IdUsuario { get; set; }

    [Required(ErrorMessage = "IdUsuarioSolicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Request para transferir propriedade
/// </summary>
public class TransferirPropriedadeRequest
{
    [Required(ErrorMessage = "IdWorkspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "IdNovoProprietario é obrigatório")]
    public Guid IdNovoProprietario { get; set; }

    [Required(ErrorMessage = "IdUsuarioSolicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Request para suspender um usuário
/// </summary>
public class SuspenderUsuarioRequest
{
    [Required(ErrorMessage = "IdWorkspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "IdUsuario é obrigatório")]
    public Guid IdUsuario { get; set; }

    [Required(ErrorMessage = "IdUsuarioSolicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Request para reativar um usuário
/// </summary>
public class ReativarUsuarioRequest
{
    [Required(ErrorMessage = "IdWorkspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "IdUsuario é obrigatório")]
    public Guid IdUsuario { get; set; }

    [Required(ErrorMessage = "IdUsuarioSolicitante é obrigatório")]
    public Guid IdUsuarioSolicitante { get; set; }
}

