using DomainObjects.Extensions;
using Microsoft.AspNetCore.Mvc;
using ManagementApplication.Services;
using ManagementDomain.Dtos;
using MicroserviceCore.Controller;

namespace ManagementAPI.Controllers;

/// <summary>
/// Controller para gerenciamento de hierarquia de workspaces (matriz/filial)
/// </summary>
[Route("api/management/hierarquia")]
public class HierarquiaWorkspaceController(IManagementFacade facade) : BaseController
{
    private readonly IManagementFacade _facade = facade;

    // ============================================
    // CRIAÇÃO E VALIDAÇÃO
    // ============================================

    /// <summary>
    /// Cria um workspace filial vinculado a uma matriz
    /// </summary>
    [HttpPost("filial")]
    public async Task<ActionResult> CriarFilial([FromBody] CriarWorkspaceFilialRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.CriarFilialAsync(
            request.IdWorkspaceMatriz,
            request.NomeFilial,
            request.Dominio,
            request.LimiteFiliais,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível criar a filial. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Valida se um workspace pode criar uma filial
    /// </summary>
    [HttpGet("validar-criacao/{idWorkspaceMatriz:guid}")]
    public async Task<ActionResult> ValidarCriacaoFilial(
        Guid idWorkspaceMatriz,
        [FromQuery] Guid idUsuarioSolicitante)
    {
        if (idWorkspaceMatriz == Guid.Empty)
        {
            AdicionarErrosProcessamento("ID da matriz é obrigatório.");
            return CustomResponse();
        }

        if (idUsuarioSolicitante == Guid.Empty)
        {
            AdicionarErrosProcessamento("ID do usuário solicitante é obrigatório.");
            return CustomResponse();
        }

        var retorno = await _facade.ValidarCriacaoFilialAsync(
            idWorkspaceMatriz,
            idUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível validar a criação de filial. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    // ============================================
    // CONSULTA E LISTAGEM
    // ============================================

    /// <summary>
    /// Lista a hierarquia completa de um workspace (matriz e filiais)
    /// </summary>
    [HttpGet("listar/{idWorkspace:guid}")]
    public async Task<ActionResult> ListarHierarquia(
        Guid idWorkspace,
        [FromQuery] bool incluirInativos = false,
        [FromQuery] Guid idUsuarioSolicitante = default)
    {
        if (idWorkspace == Guid.Empty)
        {
            AdicionarErrosProcessamento("ID do workspace é obrigatório.");
            return CustomResponse();
        }

        if (idUsuarioSolicitante == Guid.Empty)
        {
            AdicionarErrosProcessamento("ID do usuário solicitante é obrigatório.");
            return CustomResponse();
        }

        var retorno = await _facade.ListarHierarquiaAsync(
            idWorkspace,
            incluirInativos,
            idUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível listar a hierarquia. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    // ============================================
    // TRANSFERÊNCIA
    // ============================================

    /// <summary>
    /// Transfere uma filial para outra matriz
    /// </summary>
    [HttpPost("transferir-filial")]
    public async Task<ActionResult> TransferirFilial([FromBody] TransferirFilialRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.TransferirFilialAsync(
            request.IdWorkspaceFilial,
            request.IdNovaMatriz,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível transferir a filial. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Transforma uma matriz em filial de outra matriz
    /// </summary>
    [HttpPost("transformar-matriz-em-filial")]
    public async Task<ActionResult> TransformarMatrizEmFilial([FromBody] TransferirMatrizParaFilialRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.TransferirMatrizParaFilialAsync(
            request.IdWorkspaceMatriz,
            request.IdNovaMatriz,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível transformar matriz em filial. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    // ============================================
    // EXCLUSÃO
    // ============================================

    /// <summary>
    /// Exclui um workspace (soft delete)
    /// </summary>
    [HttpDelete("workspace")]
    public async Task<ActionResult> ExcluirWorkspace([FromBody] ExcluirWorkspaceRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.ExcluirWorkspaceHierarquiaAsync(
            request.IdWorkspace,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível excluir o workspace. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    // ============================================
    // DESVINCULAÇÃO
    // ============================================

    /// <summary>
    /// Desvincula filiais de uma matriz, transformando-as em matrizes independentes
    /// </summary>
    [HttpPost("desvincular-filiais")]
    public async Task<ActionResult> DesvincularFiliais([FromBody] DesvincularFiliaisRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.DesvincularFiliaisAsync(
            request.IdWorkspaceMatriz,
            request.IdsFiliais,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível desvincular as filiais. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    // ============================================
    // CONFIRMAÇÃO DE AÇÕES
    // ============================================

    /// <summary>
    /// Confirma uma ação sensível usando o token gerado
    /// </summary>
    [HttpPost("confirmar-acao")]
    public async Task<ActionResult> ConfirmarAcao([FromBody] ConfirmarAcaoRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.ConfirmarAcaoHierarquiaAsync(
            request.Token,
            request.IdUsuario
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível confirmar a ação. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    // ============================================
    // ATUALIZAÇÃO DE LIMITE
    // ============================================

    /// <summary>
    /// Atualiza o limite de filiais que uma matriz pode criar
    /// </summary>
    [HttpPut("limite-filiais")]
    public async Task<ActionResult> AtualizarLimiteFiliais([FromBody] AtualizarLimiteFiliaisRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.AtualizarLimiteFiliaisAsync(
            request.IdWorkspace,
            request.NovoLimite,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível atualizar o limite de filiais. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }
}
