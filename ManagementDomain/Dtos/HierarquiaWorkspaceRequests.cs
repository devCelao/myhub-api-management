namespace ManagementDomain.Dtos;

// ============================================
// DTOs para Criação de Filial
// ============================================

/// <summary>
/// Request para criar um workspace filial
/// </summary>
public class CriarWorkspaceFilialRequest
{
    public Guid IdWorkspaceMatriz { get; set; }
    public string NomeFilial { get; set; } = string.Empty;
    public string? Dominio { get; set; }
    public int LimiteFiliais { get; set; } = 0;
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Response da criação de filial
/// </summary>
public class CriarWorkspaceFilialResponse
{
    public bool Sucesso { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public Guid? IdWorkspaceFilial { get; set; }
    public string? Slug { get; set; }
    public WorkspaceHierarquiaDto? Workspace { get; set; }
}

// ============================================
// DTOs para Transferência de Workspace
// ============================================

/// <summary>
/// Request para transferir uma filial para outra matriz
/// </summary>
public class TransferirFilialRequest
{
    public Guid IdWorkspaceFilial { get; set; }
    public Guid IdNovaMatriz { get; set; }
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Request para transformar uma matriz em filial
/// </summary>
public class TransferirMatrizParaFilialRequest
{
    public Guid IdWorkspaceMatriz { get; set; }
    public Guid IdNovaMatriz { get; set; }
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Response da solicitação de transferência (requer confirmação)
/// </summary>
public class TransferenciaWorkspaceResponse
{
    public bool Sucesso { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public bool RequerConfirmacao { get; set; }
    public string? TokenConfirmacao { get; set; }
    public DateTime? DataExpiracao { get; set; }
}

// ============================================
// DTOs para Exclusão
// ============================================

/// <summary>
/// Request para excluir workspace (matriz ou filial)
/// </summary>
public class ExcluirWorkspaceRequest
{
    public Guid IdWorkspace { get; set; }
    public Guid IdUsuarioSolicitante { get; set; }
    public bool ForcarExclusao { get; set; } = false;
}

/// <summary>
/// Response da solicitação de exclusão
/// </summary>
public class ExcluirWorkspaceResponse
{
    public bool Sucesso { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public bool RequerConfirmacao { get; set; }
    public string? TokenConfirmacao { get; set; }
    public DateTime? DataExpiracao { get; set; }
    public int? QuantidadeFiliais { get; set; }
    public List<string>? NomesFiliais { get; set; }
}

// ============================================
// DTOs para Desvinculação
// ============================================

/// <summary>
/// Request para desvincular filiais de uma matriz
/// </summary>
public class DesvincularFiliaisRequest
{
    public Guid IdWorkspaceMatriz { get; set; }
    public List<Guid> IdsFiliais { get; set; } = new();
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Response da desvinculação
/// </summary>
public class DesvincularFiliaisResponse
{
    public bool Sucesso { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public bool RequerConfirmacao { get; set; }
    public string? TokenConfirmacao { get; set; }
    public DateTime? DataExpiracao { get; set; }
    public int QuantidadeFiliaisDesvinculadas { get; set; }
}

// ============================================
// DTOs para Confirmação de Ações
// ============================================

/// <summary>
/// Request para confirmar uma ação com token
/// </summary>
public class ConfirmarAcaoRequest
{
    public string Token { get; set; } = string.Empty;
    public Guid IdUsuario { get; set; }
}

/// <summary>
/// Response da confirmação
/// </summary>
public class ConfirmarAcaoResponse
{
    public bool Sucesso { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public TipoAcaoConfirmada? TipoAcao { get; set; }
}

public enum TipoAcaoConfirmada
{
    ExclusaoMatrizComFiliais = 1,
    TransferirFilialParaMatriz = 2,
    TransferirMatrizParaFilial = 3,
    DesvincularFiliais = 4
}

// ============================================
// DTOs de Consulta e Listagem
// ============================================

/// <summary>
/// DTO para representar workspace na hierarquia
/// </summary>
public class WorkspaceHierarquiaDto
{
    public Guid IdWorkspace { get; set; }
    public Guid? IdWorkspacePai { get; set; }
    public string NomeWorkspace { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Dominio { get; set; }
    public string Plano { get; set; } = string.Empty;
    public int LimiteFiliais { get; set; }
    public int QuantidadeFiliais { get; set; }
    public bool IndAtivo { get; set; }
    public DateTime DataCriacao { get; set; }
    public bool IsMatriz => IdWorkspacePai == null;
    public bool PodeAdicionarFiliais => LimiteFiliais > QuantidadeFiliais;
}

/// <summary>
/// Request para listar hierarquia de workspaces
/// </summary>
public class ListarHierarquiaWorkspaceRequest
{
    public Guid IdWorkspace { get; set; }
    public bool IncluirFiliais { get; set; } = true;
    public bool IncluirInativos { get; set; } = false;
}

/// <summary>
/// Response com a hierarquia completa
/// </summary>
public class ListarHierarquiaWorkspaceResponse
{
    public bool Sucesso { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public WorkspaceHierarquiaDto? WorkspaceMatriz { get; set; }
    public List<WorkspaceHierarquiaDto> Filiais { get; set; } = new();
    public int TotalFiliais { get; set; }
    public int FiliaisAtivas { get; set; }
}

/// <summary>
/// Request para atualizar limite de filiais
/// </summary>
public class AtualizarLimiteFiliaisRequest
{
    public Guid IdWorkspace { get; set; }
    public int NovoLimite { get; set; }
    public Guid IdUsuarioSolicitante { get; set; }
}

/// <summary>
/// Response da atualização de limite
/// </summary>
public class AtualizarLimiteFiliaisResponse
{
    public bool Sucesso { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public int LimiteAnterior { get; set; }
    public int LimiteAtual { get; set; }
}

/// <summary>
/// Request para validar se pode criar filial
/// </summary>
public class ValidarCriacaoFilialRequest
{
    public Guid IdWorkspaceMatriz { get; set; }
}

/// <summary>
/// Response da validação
/// </summary>
public class ValidarCriacaoFilialResponse
{
    public bool PodeCriar { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public int LimiteFiliais { get; set; }
    public int FiliaisAtuais { get; set; }
    public int FiliaisDisponiveis { get; set; }
}

