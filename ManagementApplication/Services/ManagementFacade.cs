using ManagementApplication.Services.Convite;
using ManagementApplication.Services.GestaoUsuario;
using ManagementApplication.Services.Identity;
using ManagementApplication.Services.Organization;
using ManagementApplication.Services.Profile;
using MicroserviceCore.Respostas;

namespace ManagementApplication.Services;

/// <summary>
/// Facade principal para gerenciamento - Orquestra todos os services especializados
/// Implementa o padrão Facade para simplificar o acesso aos services pela API
/// </summary>
public class ManagementFacade(
    IUsuarioService usuarioService,
    IAtivacaoContaService ativacaoContaService,
    IConviteService conviteService,
    IPerfilService perfilService,
    IGestaoUsuarioService gestaoUsuarioService,
    IGestaoWorkspaceService gestaoWorkspaceService,
    IHierarquiaWorkspaceService hierarquiaWorkspaceService) : IManagementFacade
{
    private readonly IUsuarioService _usuarioService = usuarioService;
    private readonly IAtivacaoContaService _ativacaoContaService = ativacaoContaService;
    private readonly IConviteService _conviteService = conviteService;
    private readonly IPerfilService _perfilService = perfilService;
    private readonly IGestaoUsuarioService _gestaoUsuarioService = gestaoUsuarioService;
    private readonly IGestaoWorkspaceService _gestaoWorkspaceService = gestaoWorkspaceService;
    private readonly IHierarquiaWorkspaceService _hierarquiaWorkspaceService = hierarquiaWorkspaceService;

    #region Usuários (Fase 1)

    /// <summary>
    /// Cria um novo cadastro de usuário com workspace pessoal
    /// </summary>
    public async Task<RespostaProcessamento> NovoCadastroUsuarioAsync(string nome, string email, string cpf)
        => await _usuarioService.NovoCadastroUsuarioAsync(nome, email, cpf);

    #endregion

    #region Ativação de Conta (Fase 1.5)

    /// <summary>
    /// Ativa a conta do usuário usando o token
    /// </summary>
    public async Task<RespostaProcessamento> AtivarContaAsync(string token, string? ipOrigem = null)
        => await _ativacaoContaService.AtivarContaAsync(token, ipOrigem);

    /// <summary>
    /// Reenvia token de ativação para um email
    /// </summary>
    public async Task<RespostaProcessamento> ReenviarTokenAtivacaoAsync(string email)
        => await _ativacaoContaService.ReenviarTokenAtivacaoAsync(email);

    /// <summary>
    /// Verifica se uma conta está ativada
    /// </summary>
    public async Task<RespostaProcessamento> VerificarStatusAtivacaoAsync(string email)
        => await _ativacaoContaService.VerificarStatusAtivacaoAsync(email);

    #endregion

    #region Convites (Fase 2)

    /// <summary>
    /// Cria um convite para um usuário entrar em um workspace
    /// </summary>
    public async Task<RespostaProcessamento> CriarConviteAsync(Guid idWorkspace, string email, Guid idPerfil)
        => await _conviteService.CriarConviteAsync(idWorkspace, email, idPerfil);

    /// <summary>
    /// Aceita um convite e cria o vínculo do usuário com o workspace
    /// </summary>
    public async Task<RespostaProcessamento> AceitarConviteAsync(string token, string? nome = null, string? cpf = null)
        => await _conviteService.AceitarConviteAsync(token, nome, cpf);

    /// <summary>
    /// Recusa um convite
    /// </summary>
    public async Task<RespostaProcessamento> RecusarConviteAsync(string token)
        => await _conviteService.RecusarConviteAsync(token);

    /// <summary>
    /// Lista todos os convites pendentes de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> ListarConvitesPendentesAsync(Guid idWorkspace)
        => await _conviteService.ListarConvitesPendentesAsync(idWorkspace);

    /// <summary>
    /// Expira convites antigos (job automático)
    /// </summary>
    /// TODO: Remover esse endpoint. Ele será usando por um background service.
    public async Task<int> ExpirarConvitesAntigosAsync()
        => await _conviteService.ExpirarConvitesAntigosAsync();

    #endregion

    #region Perfis (Fase 3)

    /// <summary>
    /// Cria um novo perfil customizado em um workspace
    /// </summary>
    public async Task<RespostaProcessamento> CriarPerfilAsync(Guid idWorkspace, string titulo, string? descricao, string? cor, int posicao, bool destacavel)
        => await _perfilService.CriarPerfilAsync(idWorkspace, titulo, descricao, cor, posicao, destacavel);

    /// <summary>
    /// Edita um perfil existente
    /// </summary>
    public async Task<RespostaProcessamento> EditarPerfilAsync(Guid idPerfil, string titulo, string? descricao, string? cor, int posicao, bool destacavel)
        => await _perfilService.EditarPerfilAsync(idPerfil, titulo, descricao, cor, posicao, destacavel);

    /// <summary>
    /// Remove um perfil do workspace
    /// </summary>
    public async Task<RespostaProcessamento> RemoverPerfilAsync(Guid idPerfil)
        => await _perfilService.RemoverPerfilAsync(idPerfil);

    /// <summary>
    /// Lista todos os perfis de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> ListarPerfisDoWorkspaceAsync(Guid idWorkspace)
        => await _perfilService.ListarPerfisDoWorkspaceAsync(idWorkspace);

    /// <summary>
    /// Obtém um perfil com suas permissões
    /// </summary>
    public async Task<RespostaProcessamento> ObterPerfilComPermissoesAsync(Guid idPerfil)
        => await _perfilService.ObterPerfilComPermissoesAsync(idPerfil);

    /// <summary>
    /// Atribui permissões a um perfil
    /// </summary>
    public async Task<RespostaProcessamento> AtribuirPermissoesAsync(Guid idPerfil, List<Guid> idsPermissoes)
        => await _perfilService.AtribuirPermissoesAsync(idPerfil, idsPermissoes);

    /// <summary>
    /// Remove permissões de um perfil
    /// </summary>
    public async Task<RespostaProcessamento> RemoverPermissoesAsync(Guid idPerfil, List<Guid> idsPermissoes)
        => await _perfilService.RemoverPermissoesAsync(idPerfil, idsPermissoes);

    /// <summary>
    /// Reordena a hierarquia de perfis de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> ReordenarPerfisAsync(Guid idWorkspace, Dictionary<Guid, int> ordenacao)
        => await _perfilService.ReordenarPerfisAsync(idWorkspace, ordenacao);

    #endregion

    #region Gestão de Usuários (Fase 4)

    /// <summary>
    /// Adiciona um usuário existente ao workspace via convite com token
    /// </summary>
    public async Task<RespostaProcessamento> ConvidarUsuarioAsync(Guid idWorkspace, string email, Guid idPerfil, Guid idUsuarioSolicitante)
        => await _gestaoUsuarioService.ConvidarUsuarioAsync(idWorkspace, email, idPerfil, idUsuarioSolicitante);

    /// <summary>
    /// Remove um usuário do workspace
    /// </summary>
    public async Task<RespostaProcessamento> RemoverUsuarioDoWorkspaceAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante)
        => await _gestaoUsuarioService.RemoverUsuarioDoWorkspaceAsync(idWorkspace, idUsuario, idUsuarioSolicitante);

    /// <summary>
    /// Altera o perfil de um usuário no workspace
    /// </summary>
    public async Task<RespostaProcessamento> AlterarPerfilUsuarioAsync(Guid idWorkspace, Guid idUsuario, Guid novoIdPerfil, Guid idUsuarioSolicitante)
        => await _gestaoUsuarioService.AlterarPerfilUsuarioAsync(idWorkspace, idUsuario, novoIdPerfil, idUsuarioSolicitante);

    /// <summary>
    /// Promove um usuário a administrador do workspace
    /// </summary>
    public async Task<RespostaProcessamento> PromoverAdminAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante)
        => await _gestaoUsuarioService.PromoverAdminAsync(idWorkspace, idUsuario, idUsuarioSolicitante);

    /// <summary>
    /// Rebaixa um administrador a usuário comum
    /// </summary>
    public async Task<RespostaProcessamento> RebaixarAdminAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante)
        => await _gestaoUsuarioService.RebaixarAdminAsync(idWorkspace, idUsuario, idUsuarioSolicitante);

    /// <summary>
    /// Transfere a propriedade do workspace para outro usuário
    /// </summary>
    public async Task<RespostaProcessamento> TransferirPropriedadeAsync(Guid idWorkspace, Guid idNovoProprietario, Guid idUsuarioSolicitante)
        => await _gestaoUsuarioService.TransferirPropriedadeAsync(idWorkspace, idNovoProprietario, idUsuarioSolicitante);

    /// <summary>
    /// Lista todos os usuários de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> ListarUsuariosDoWorkspaceAsync(Guid idWorkspace)
        => await _gestaoUsuarioService.ListarUsuariosDoWorkspaceAsync(idWorkspace);

    /// <summary>
    /// Suspende o acesso de um usuário ao workspace
    /// </summary>
    public async Task<RespostaProcessamento> SuspenderUsuarioAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante)
        => await _gestaoUsuarioService.SuspenderUsuarioAsync(idWorkspace, idUsuario, idUsuarioSolicitante);

    /// <summary>
    /// Reativa o acesso de um usuário suspenso
    /// </summary>
    public async Task<RespostaProcessamento> ReativarUsuarioAsync(Guid idWorkspace, Guid idUsuario, Guid idUsuarioSolicitante)
        => await _gestaoUsuarioService.ReativarUsuarioAsync(idWorkspace, idUsuario, idUsuarioSolicitante);

    #endregion

    #region Gestão de Workspaces (Fase 5)

    /// <summary>
    /// Edita as informações básicas de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> EditarWorkspaceAsync(Guid idWorkspace, string novoNome, string? novoDominio, Guid idUsuarioSolicitante)
        => await _gestaoWorkspaceService.EditarWorkspaceAsync(idWorkspace, novoNome, novoDominio, idUsuarioSolicitante);

    /// <summary>
    /// Desativa um workspace (soft delete)
    /// </summary>
    public async Task<RespostaProcessamento> DesativarWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante)
        => await _gestaoWorkspaceService.DesativarWorkspaceAsync(idWorkspace, idUsuarioSolicitante);

    /// <summary>
    /// Reativa um workspace desativado
    /// </summary>
    public async Task<RespostaProcessamento> ReativarWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante)
        => await _gestaoWorkspaceService.ReativarWorkspaceAsync(idWorkspace, idUsuarioSolicitante);

    /// <summary>
    /// Altera o plano de assinatura do workspace
    /// </summary>
    public async Task<RespostaProcessamento> AlterarPlanoAsync(Guid idWorkspace, DomainObjects.Enums.TipoPlano novoPlano, Guid idUsuarioSolicitante)
        => await _gestaoWorkspaceService.AlterarPlanoAsync(idWorkspace, novoPlano, idUsuarioSolicitante);

    /// <summary>
    /// Obtém informações detalhadas de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> ObterDetalhesWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante)
        => await _gestaoWorkspaceService.ObterDetalhesWorkspaceAsync(idWorkspace, idUsuarioSolicitante);

    /// <summary>
    /// Lista todos os workspaces de um usuário
    /// </summary>
    public async Task<RespostaProcessamento> ListarWorkspacesDoUsuarioAsync(Guid idUsuario)
        => await _gestaoWorkspaceService.ListarWorkspacesDoUsuarioAsync(idUsuario);

    /// <summary>
    /// Obtém estatísticas do workspace
    /// </summary>
    public async Task<RespostaProcessamento> ObterEstatisticasWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante)
        => await _gestaoWorkspaceService.ObterEstatisticasWorkspaceAsync(idWorkspace, idUsuarioSolicitante);

    #endregion

    #region Gestão de Filiais (Fase 6)

    /// <summary>
    /// Cria um workspace filial vinculado a uma matriz
    /// </summary>
    public async Task<RespostaProcessamento> CriarFilialAsync(Guid idWorkspaceMatriz, string nomeFilial, string? dominio, int limiteFiliais, Guid idUsuarioSolicitante)
        => await _hierarquiaWorkspaceService.CriarFilialAsync(idWorkspaceMatriz, nomeFilial, dominio, limiteFiliais, idUsuarioSolicitante);

    /// <summary>
    /// Valida se um workspace pode criar uma filial
    /// </summary>
    public async Task<RespostaProcessamento> ValidarCriacaoFilialAsync(Guid idWorkspaceMatriz, Guid idUsuarioSolicitante)
        => await _hierarquiaWorkspaceService.ValidarCriacaoFilialAsync(idWorkspaceMatriz, idUsuarioSolicitante);

    /// <summary>
    /// Lista a hierarquia completa de um workspace (matriz e filiais)
    /// </summary>
    public async Task<RespostaProcessamento> ListarHierarquiaAsync(Guid idWorkspace, bool incluirInativos, Guid idUsuarioSolicitante)
        => await _hierarquiaWorkspaceService.ListarHierarquiaAsync(idWorkspace, incluirInativos, idUsuarioSolicitante);

    /// <summary>
    /// Transfere uma filial para outra matriz
    /// </summary>
    public async Task<RespostaProcessamento> TransferirFilialAsync(Guid idWorkspaceFilial, Guid idNovaMatriz, Guid idUsuarioSolicitante)
        => await _hierarquiaWorkspaceService.TransferirFilialAsync(idWorkspaceFilial, idNovaMatriz, idUsuarioSolicitante);

    /// <summary>
    /// Transforma uma matriz em filial de outra matriz
    /// </summary>
    public async Task<RespostaProcessamento> TransferirMatrizParaFilialAsync(Guid idWorkspaceMatriz, Guid idNovaMatriz, Guid idUsuarioSolicitante)
        => await _hierarquiaWorkspaceService.TransferirMatrizParaFilialAsync(idWorkspaceMatriz, idNovaMatriz, idUsuarioSolicitante);

    /// <summary>
    /// Exclui um workspace (matriz ou filial)
    /// </summary>
    public async Task<RespostaProcessamento> ExcluirWorkspaceHierarquiaAsync(Guid idWorkspace, Guid idUsuarioSolicitante)
        => await _hierarquiaWorkspaceService.ExcluirWorkspaceAsync(idWorkspace, idUsuarioSolicitante);

    /// <summary>
    /// Desvincula filiais de uma matriz, transformando-as em matrizes independentes
    /// </summary>
    public async Task<RespostaProcessamento> DesvincularFiliaisAsync(Guid idWorkspaceMatriz, List<Guid> idsFiliais, Guid idUsuarioSolicitante)
        => await _hierarquiaWorkspaceService.DesvincularFiliaisAsync(idWorkspaceMatriz, idsFiliais, idUsuarioSolicitante);

    /// <summary>
    /// Confirma uma ação que requer token de confirmação
    /// </summary>
    public async Task<RespostaProcessamento> ConfirmarAcaoHierarquiaAsync(string token, Guid idUsuario)
        => await _hierarquiaWorkspaceService.ConfirmarAcaoAsync(token, idUsuario);

    /// <summary>
    /// Atualiza o limite de filiais de um workspace matriz
    /// </summary>
    public async Task<RespostaProcessamento> AtualizarLimiteFiliaisAsync(Guid idWorkspace, int novoLimite, Guid idUsuarioSolicitante)
        => await _hierarquiaWorkspaceService.AtualizarLimiteFiliaisAsync(idWorkspace, novoLimite, idUsuarioSolicitante);

    #endregion
}

