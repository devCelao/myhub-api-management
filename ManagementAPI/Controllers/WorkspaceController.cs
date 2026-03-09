using DomainObjects.Extensions;
using ManagementApplication.Services;
using ManagementDomain.Dtos;
using MicroserviceCore.Controller;
using Microsoft.AspNetCore.Mvc;

namespace ManagementAPI.Controllers;

/// <summary>
/// Controller para gerenciamento de workspaces (edição, ativação, planos e estatísticas)
/// </summary>
[Route("api/management/workspace")]
public class WorkspaceController(IManagementFacade facade) : BaseController
{
    private readonly IManagementFacade _facade = facade;
    #region Fase 5 - Gestão de Workspaces

    /// <summary>
    /// Edita as informações básicas de um workspace
    /// </summary>
    [HttpPut("editar")]
    public async Task<ActionResult> EditarWorkspace([FromBody] EditarWorkspaceRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.EditarWorkspaceAsync(
            request.IdWorkspace,
            request.NovoNome,
            request.NovoDominio,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível editar o workspace. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Desativa um workspace (soft delete)
    /// </summary>
    [HttpPost("desativar")]
    public async Task<ActionResult> DesativarWorkspace([FromBody] DesativarWorkspaceRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.DesativarWorkspaceAsync(
            request.IdWorkspace,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível desativar o workspace. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Reativa um workspace desativado
    /// </summary>
    [HttpPost("reativar")]
    public async Task<ActionResult> ReativarWorkspace([FromBody] ReativarWorkspaceRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.ReativarWorkspaceAsync(
            request.IdWorkspace,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível reativar o workspace. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Altera o plano de assinatura do workspace
    /// </summary>
    [HttpPut("alterar-plano")]
    public async Task<ActionResult> AlterarPlanoWorkspace([FromBody] AlterarPlanoWorkspaceRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.AlterarPlanoAsync(
            request.IdWorkspace,
            request.NovoPlano,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível alterar o plano. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Obtém informações detalhadas de um workspace
    /// </summary>
    [HttpGet("{idWorkspace:guid}/detalhes")]
    public async Task<ActionResult> ObterDetalhesWorkspace(Guid idWorkspace, [FromQuery] Guid idUsuarioSolicitante)
    {
        var retorno = await _facade.ObterDetalhesWorkspaceAsync(idWorkspace, idUsuarioSolicitante);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível obter os detalhes do workspace. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Lista todos os workspaces de um usuário
    /// </summary>
    [HttpGet("usuario/{idUsuario:guid}")]
    public async Task<ActionResult> ListarWorkspacesDoUsuario(Guid idUsuario)
    {
        var retorno = await _facade.ListarWorkspacesDoUsuarioAsync(idUsuario);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível listar os workspaces. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Obtém estatísticas do workspace
    /// </summary>
    [HttpGet("{idWorkspace:guid}/estatisticas")]
    public async Task<ActionResult> ObterEstatisticasWorkspace(Guid idWorkspace, [FromQuery] Guid idUsuarioSolicitante)
    {
        var retorno = await _facade.ObterEstatisticasWorkspaceAsync(idWorkspace, idUsuarioSolicitante);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível obter as estatísticas. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    #endregion
}
