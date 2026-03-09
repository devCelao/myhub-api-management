using DomainObjects.Extensions;
using ManagementApplication.Services;
using ManagementDomain.Dtos;
using MicroserviceCore.Controller;
using Microsoft.AspNetCore.Mvc;

namespace ManagementAPI.Controllers;

/// <summary>
/// Controller para gerenciamento de perfis e permissões em workspaces
/// </summary>
[Route("api/management/perfil")]
public class PerfilController(IManagementFacade facade) : BaseController
{
    private readonly IManagementFacade _facade = facade;
    #region Fase 3 - Gestão de Perfis

    /// <summary>
    /// Cria um novo perfil customizado em um workspace
    /// </summary>
    [HttpPost("criar")]
    public async Task<ActionResult> CriarPerfil([FromBody] CriarPerfilRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.CriarPerfilAsync(
            request.IdWorkspace,
            request.Titulo,
            request.Descricao,
            request.Cor,
            request.Posicao,
            request.Destacavel
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível criar o perfil. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Edita um perfil existente
    /// </summary>
    [HttpPut("editar")]
    public async Task<ActionResult> EditarPerfil([FromBody] EditarPerfilRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.EditarPerfilAsync(
            request.IdPerfil,
            request.Titulo,
            request.Descricao,
            request.Cor,
            request.Posicao,
            request.Destacavel
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível editar o perfil. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Remove um perfil do workspace
    /// </summary>
    [HttpDelete("remover/{idPerfil:guid}")]
    public async Task<ActionResult> RemoverPerfil(Guid idPerfil)
    {
        var retorno = await _facade.RemoverPerfilAsync(idPerfil);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível remover o perfil. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Lista todos os perfis de um workspace
    /// </summary>
    [HttpGet("listar/{idWorkspace:guid}")]
    public async Task<ActionResult> ListarPerfis(Guid idWorkspace)
    {
        var retorno = await _facade.ListarPerfisDoWorkspaceAsync(idWorkspace);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível listar os perfis. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Obtém um perfil com suas permissões
    /// </summary>
    [HttpGet("{idPerfil:guid}/permissoes")]
    public async Task<ActionResult> ObterPerfilComPermissoes(Guid idPerfil)
    {
        var retorno = await _facade.ObterPerfilComPermissoesAsync(idPerfil);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível obter o perfil. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Atribui permissões a um perfil
    /// </summary>
    [HttpPost("permissoes/atribuir")]
    public async Task<ActionResult> AtribuirPermissoes([FromBody] AtribuirPermissoesRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.AtribuirPermissoesAsync(request.IdPerfil, request.IdsPermissoes);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível atribuir as permissões. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Remove permissões de um perfil
    /// </summary>
    [HttpPost("permissoes/remover")]
    public async Task<ActionResult> RemoverPermissoes([FromBody] RemoverPermissoesRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.RemoverPermissoesAsync(request.IdPerfil, request.IdsPermissoes);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível remover as permissões. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Reordena a hierarquia de perfis de um workspace
    /// </summary>
    [HttpPut("reordenar")]
    public async Task<ActionResult> ReordenarPerfis([FromBody] ReordenarPerfisRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.ReordenarPerfisAsync(request.IdWorkspace, request.Ordenacao);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível reordenar os perfis. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    #endregion
}
