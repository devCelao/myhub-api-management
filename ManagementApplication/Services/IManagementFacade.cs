using MicroserviceCore.Respostas;

namespace ManagementApplication.Services;

/// <summary>
/// Facade principal para gerenciamento - Interface única consumida pela API
/// Orquestra todos os services especializados (Usuario, Convite, Perfil, Workspace)
/// </summary>
public interface IManagementFacade
{
    #region Usuários (Fase 1)

    /// <summary>
    /// Cria um novo cadastro de usuário com workspace pessoal
    /// </summary>
    Task<RespostaProcessamento> NovoCadastroUsuarioAsync(string nome, string email, string cpf);

    #endregion

    #region Ativação de Conta (Fase 1.5)

    /// <summary>
    /// Ativa a conta do usuário usando o token
    /// </summary>
    Task<RespostaProcessamento> AtivarContaAsync(string token, string? ipOrigem = null);
    
    /// <summary>
    /// Reenvia token de ativação para um email
    /// </summary>
    Task<RespostaProcessamento> ReenviarTokenAtivacaoAsync(string email);
    
    /// <summary>
    /// Verifica se uma conta está ativada
    /// </summary>
    Task<RespostaProcessamento> VerificarStatusAtivacaoAsync(string email);

    #endregion

    #region Convites (Fase 2)

    /// <summary>
    /// Cria um convite para um usuário entrar em um workspace
    /// </summary>
    Task<RespostaProcessamento> CriarConviteAsync(Guid idWorkspace, string email, Guid idPerfil);

    /// <summary>
    /// Aceita um convite e cria o vínculo do usuário com o workspace
    /// </summary>
    Task<RespostaProcessamento> AceitarConviteAsync(string token, string? nome = null, string? cpf = null);

    /// <summary>
    /// Recusa um convite
    /// </summary>
    Task<RespostaProcessamento> RecusarConviteAsync(string token);

    /// <summary>
    /// Lista todos os convites pendentes de um workspace
    /// </summary>
    Task<RespostaProcessamento> ListarConvitesPendentesAsync(Guid idWorkspace);

    /// <summary>
    /// Expira convites antigos (job automático)
    /// </summary>
    Task<int> ExpirarConvitesAntigosAsync();

    #endregion

    #region Perfis (Fase 3)

    /// <summary>
    /// Cria um novo perfil customizado em um workspace
    /// </summary>
    Task<RespostaProcessamento> CriarPerfilAsync(Guid idWorkspace, string titulo, string? descricao, string? cor, int posicao, bool destacavel);

    /// <summary>
    /// Edita um perfil existente
    /// </summary>
    Task<RespostaProcessamento> EditarPerfilAsync(Guid idPerfil, string titulo, string? descricao, string? cor, int posicao, bool destacavel);

    /// <summary>
    /// Remove um perfil do workspace
    /// </summary>
    Task<RespostaProcessamento> RemoverPerfilAsync(Guid idPerfil);

    /// <summary>
    /// Lista todos os perfis de um workspace
    /// </summary>
    Task<RespostaProcessamento> ListarPerfisDoWorkspaceAsync(Guid idWorkspace);

    /// <summary>
    /// Obtém um perfil com suas permissões
    /// </summary>
    Task<RespostaProcessamento> ObterPerfilComPermissoesAsync(Guid idPerfil);

    /// <summary>
    /// Atribui permissões a um perfil
    /// </summary>
    Task<RespostaProcessamento> AtribuirPermissoesAsync(Guid idPerfil, List<Guid> idsPermissoes);

    /// <summary>
    /// Remove permissões de um perfil
    /// </summary>
    Task<RespostaProcessamento> RemoverPermissoesAsync(Guid idPerfil, List<Guid> idsPermissoes);

    /// <summary>
    /// Reordena a hierarquia de perfis de um workspace
    /// </summary>
    Task<RespostaProcessamento> ReordenarPerfisAsync(Guid idWorkspace, Dictionary<Guid, int> ordenacao);

    #endregion

    #region Gestão de Usuários (Fase 4)

    /// <summary>
    /// Adiciona um usuário existente ao workspace via convite com token
    /// </summary>
    Task<RespostaProcessamento> ConvidarUsuarioAsync(Guid idWorkspace, string email, Guid idPerfil, Guid idUsuarioSolicitante);

    /// <summary>
    /// Remove um usuário do workspace
    /// </summary>
    Task<RespostaProcessamento> RemoverUsuarioDoWorkspaceAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante);

    /// <summary>
    /// Altera o perfil de um usuário no workspace
    /// </summary>
    Task<RespostaProcessamento> AlterarPerfilUsuarioAsync(Guid idWorkspace, Guid idUsuario, Guid novoIdPerfil, Guid idUsuarioSolicitante);

    /// <summary>
    /// Promove um usuário a administrador do workspace
    /// </summary>
    Task<RespostaProcessamento> PromoverAdminAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante);

    /// <summary>
    /// Rebaixa um administrador a usuário comum
    /// </summary>
    Task<RespostaProcessamento> RebaixarAdminAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante);

    /// <summary>
    /// Transfere a propriedade do workspace para outro usuário
    /// </summary>
    Task<RespostaProcessamento> TransferirPropriedadeAsync(Guid idWorkspace, Guid idNovoProprietario, Guid idUsuarioSolicitante);

    /// <summary>
    /// Lista todos os usuários de um workspace
    /// </summary>
    Task<RespostaProcessamento> ListarUsuariosDoWorkspaceAsync(Guid idWorkspace);

    /// <summary>
    /// Suspende o acesso de um usuário ao workspace
    /// </summary>
    Task<RespostaProcessamento> SuspenderUsuarioAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante);

    /// <summary>
    /// Reativa o acesso de um usuário suspenso
    /// </summary>
    Task<RespostaProcessamento> ReativarUsuarioAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante);

    #endregion

    #region Gestão de Workspaces (Fase 5)

    /// <summary>
    /// Edita as informações básicas de um workspace
    /// </summary>
    Task<RespostaProcessamento> EditarWorkspaceAsync(Guid idWorkspace, string novoNome, string? novoDominio, Guid idUsuarioSolicitante);

    /// <summary>
    /// Desativa um workspace (soft delete)
    /// </summary>
    Task<RespostaProcessamento> DesativarWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante);

    /// <summary>
    /// Reativa um workspace desativado
    /// </summary>
    Task<RespostaProcessamento> ReativarWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante);

    /// <summary>
    /// Altera o plano de assinatura do workspace
    /// </summary>
    Task<RespostaProcessamento> AlterarPlanoAsync(Guid idWorkspace, DomainObjects.Enums.TipoPlano novoPlano, Guid idUsuarioSolicitante);

    /// <summary>
    /// Obtém informações detalhadas de um workspace
    /// </summary>
    Task<RespostaProcessamento> ObterDetalhesWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante);

    /// <summary>
    /// Lista todos os workspaces de um usuário
    /// </summary>
    Task<RespostaProcessamento> ListarWorkspacesDoUsuarioAsync(Guid idUsuario);

    /// <summary>
    /// Obtém estatísticas do workspace
    /// </summary>
    Task<RespostaProcessamento> ObterEstatisticasWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante);

    #endregion

    #region Gestão de Filiais (Fase 6)

    /// <summary>
    /// Cria um workspace filial vinculado a uma matriz
    /// </summary>
    Task<RespostaProcessamento> CriarFilialAsync(Guid idWorkspaceMatriz, string nomeFilial, string? dominio, int limiteFiliais, Guid idUsuarioSolicitante);

    /// <summary>
    /// Valida se um workspace pode criar uma filial
    /// </summary>
    Task<RespostaProcessamento> ValidarCriacaoFilialAsync(Guid idWorkspaceMatriz, Guid idUsuarioSolicitante);

    /// <summary>
    /// Lista a hierarquia completa de um workspace (matriz e filiais)
    /// </summary>
    Task<RespostaProcessamento> ListarHierarquiaAsync(Guid idWorkspace, bool incluirInativos, Guid idUsuarioSolicitante);

    /// <summary>
    /// Transfere uma filial para outra matriz
    /// </summary>
    Task<RespostaProcessamento> TransferirFilialAsync(Guid idWorkspaceFilial, Guid idNovaMatriz, Guid idUsuarioSolicitante);

    /// <summary>
    /// Transforma uma matriz em filial de outra matriz
    /// </summary>
    Task<RespostaProcessamento> TransferirMatrizParaFilialAsync(Guid idWorkspaceMatriz, Guid idNovaMatriz, Guid idUsuarioSolicitante);

    /// <summary>
    /// Exclui um workspace (matriz ou filial)
    /// </summary>
    Task<RespostaProcessamento> ExcluirWorkspaceHierarquiaAsync(Guid idWorkspace, Guid idUsuarioSolicitante);

    /// <summary>
    /// Desvincula filiais de uma matriz, transformando-as em matrizes independentes
    /// </summary>
    Task<RespostaProcessamento> DesvincularFiliaisAsync(Guid idWorkspaceMatriz, List<Guid> idsFiliais, Guid idUsuarioSolicitante);

    /// <summary>
    /// Confirma uma ação que requer token de confirmação
    /// </summary>
    Task<RespostaProcessamento> ConfirmarAcaoHierarquiaAsync(string token, Guid idUsuario);

    /// <summary>
    /// Atualiza o limite de filiais de um workspace matriz
    /// </summary>
    Task<RespostaProcessamento> AtualizarLimiteFiliaisAsync(Guid idWorkspace, int novoLimite, Guid idUsuarioSolicitante);

    #endregion
}

