using DomainObjects.Extensions;
using ManagementApplication.Services;
using ManagementDomain.Dtos;
using MicroserviceCore.Controller;
using Microsoft.AspNetCore.Mvc;

namespace ManagementAPI.Controllers;

/// <summary>
/// Controller para gerenciamento de convites de usuários para workspaces
/// </summary>
[Route("api/management/convite")]
public class ConviteController(IManagementFacade facade) : BaseController
{
    private readonly IManagementFacade _facade = facade;
    #region Fase 2 - Sistema de Convites

    /// <summary>
    /// Cria um convite para um usuário entrar em um workspace
    /// </summary>
    [HttpPost("criar")]
    public async Task<ActionResult> CriarConvite([FromBody] CriarConviteRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.CriarConviteAsync(
            request.IdWorkspace,
            request.Email,
            request.IdPerfil
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível criar o convite. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Aceita um convite para entrar em um workspace
    /// </summary>
    [HttpPost("aceitar")]
    public async Task<ActionResult> AceitarConvite([FromBody] AceitarConviteRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.AceitarConviteAsync(
            request.Token,
            request.Nome,
            request.Cpf
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível aceitar o convite. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Recusa um convite para entrar em um workspace
    /// </summary>
    [HttpPost("recusar")]
    public async Task<ActionResult> RecusarConvite([FromBody] RecusarConviteRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.RecusarConviteAsync(request.Token);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível recusar o convite. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Lista todos os convites pendentes de um workspace
    /// </summary>
    [HttpGet("pendentes/{idWorkspace:guid}")]
    public async Task<ActionResult> ListarConvitesPendentes(Guid idWorkspace)
    {
        var retorno = await _facade.ListarConvitesPendentesAsync(idWorkspace);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível listar os convites. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Job para expirar convites antigos (uso interno/agendado)
    /// </summary>
    [HttpPost("expirar")]
    public async Task<ActionResult> ExpirarConvitesAntigos()
    {
        var totalExpirados = await _facade.ExpirarConvitesAntigosAsync();
        return Ok(new { TotalExpirados = totalExpirados });
    }

    #endregion
}
