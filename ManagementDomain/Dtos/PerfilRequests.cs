using System.ComponentModel.DataAnnotations;

namespace ManagementDomain.Dtos;

/// <summary>
/// Request para criar um novo perfil
/// </summary>
public class CriarPerfilRequest
{
    [Required(ErrorMessage = "IdWorkspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "Título é obrigatório")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Título deve ter entre 2 e 100 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres")]
    public string? Descricao { get; set; }

    [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Cor deve estar no formato hexadecimal (ex: #FF5733)")]
    public string? Cor { get; set; }

    [Range(0, 10000, ErrorMessage = "Posição deve estar entre 0 e 10000")]
    public int Posicao { get; set; }

    public bool Destacavel { get; set; }
}

/// <summary>
/// Request para editar um perfil existente
/// </summary>
public class EditarPerfilRequest
{
    [Required(ErrorMessage = "IdPerfil é obrigatório")]
    public Guid IdPerfil { get; set; }

    [Required(ErrorMessage = "Título é obrigatório")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Título deve ter entre 2 e 100 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres")]
    public string? Descricao { get; set; }

    [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Cor deve estar no formato hexadecimal (ex: #FF5733)")]
    public string? Cor { get; set; }

    [Range(0, 10000, ErrorMessage = "Posição deve estar entre 0 e 10000")]
    public int Posicao { get; set; }

    public bool Destacavel { get; set; }
}

/// <summary>
/// Request para atribuir permissões a um perfil
/// </summary>
public class AtribuirPermissoesRequest
{
    [Required(ErrorMessage = "IdPerfil é obrigatório")]
    public Guid IdPerfil { get; set; }

    [Required(ErrorMessage = "É necessário informar ao menos uma permissão")]
    [MinLength(1, ErrorMessage = "É necessário informar ao menos uma permissão")]
    public List<Guid> IdsPermissoes { get; set; } = new();
}

/// <summary>
/// Request para remover permissões de um perfil
/// </summary>
public class RemoverPermissoesRequest
{
    [Required(ErrorMessage = "IdPerfil é obrigatório")]
    public Guid IdPerfil { get; set; }

    [Required(ErrorMessage = "É necessário informar ao menos uma permissão")]
    [MinLength(1, ErrorMessage = "É necessário informar ao menos uma permissão")]
    public List<Guid> IdsPermissoes { get; set; } = new();
}

/// <summary>
/// Request para reordenar perfis
/// </summary>
public class ReordenarPerfisRequest
{
    [Required(ErrorMessage = "IdWorkspace é obrigatório")]
    public Guid IdWorkspace { get; set; }

    [Required(ErrorMessage = "É necessário informar a ordenação")]
    [MinLength(1, ErrorMessage = "É necessário informar ao menos um perfil")]
    public Dictionary<Guid, int> Ordenacao { get; set; } = new();
}

