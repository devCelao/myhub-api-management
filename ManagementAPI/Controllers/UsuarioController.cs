using DomainObjects.Extensions;
using Microsoft.AspNetCore.Mvc;
using ManagementApplication.Services;
using ManagementDomain.Dtos;
using MicroserviceCore.Controller;
using Microsoft.AspNetCore.Authorization;

namespace ManagementAPI.Controllers;

/// <summary>
/// Controller para gerenciamento de usuários e workspaces
/// </summary>
[Authorize]
[Route("api/management/usuario")]
public class UsuarioController(IManagementFacade facade) : BaseController
{
    private readonly IManagementFacade _facade = facade;

    #region Fase 1 - Cadastro de Usuário

    /// <summary>
    /// Cria um novo cadastro de usuário com workspace pessoal
    /// </summary>
    [AllowAnonymous]
    [HttpPost("novo")]
    public async Task<ActionResult> NovoCadastroUsuario([FromBody] NovoCadastroRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.NovoCadastroUsuarioAsync(
            request.Nome, 
            request.Email, 
            request.Cpf
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível processar o cadastro. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    #endregion

    #region Fase 4 - Gestão de Usuários

    /// <summary>
    /// Convida um usuário para o workspace (gera token)
    /// </summary>
    [HttpPost("convidar")]
    public async Task<ActionResult> ConvidarUsuario([FromBody] ConvidarUsuarioRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.ConvidarUsuarioAsync(
            request.IdWorkspace,
            request.Email,
            request.IdPerfil,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível convidar o usuário. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Remove um usuário do workspace
    /// </summary>
    [HttpDelete("remover")]
    public async Task<ActionResult> RemoverUsuario([FromBody] RemoverUsuarioRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.RemoverUsuarioDoWorkspaceAsync(
            request.IdWorkspace,
            request.IdUsuario,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível remover o usuário. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Altera o perfil de um usuário no workspace
    /// </summary>
    [HttpPut("alterar-perfil")]
    public async Task<ActionResult> AlterarPerfilUsuario([FromBody] AlterarPerfilUsuarioRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.AlterarPerfilUsuarioAsync(
            request.IdWorkspace,
            request.IdUsuario,
            request.NovoIdPerfil,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível alterar o perfil. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Promove um usuário a administrador
    /// </summary>
    [HttpPost("promover-admin")]
    public async Task<ActionResult> PromoverAdmin([FromBody] PromoverAdminRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.PromoverAdminAsync(
            request.IdWorkspace,
            request.IdUsuario,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível promover o usuário. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Rebaixa um administrador a usuário comum
    /// </summary>
    [HttpPost("rebaixar-admin")]
    public async Task<ActionResult> RebaixarAdmin([FromBody] RebaixarAdminRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.RebaixarAdminAsync(
            request.IdWorkspace,
            request.IdUsuario,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível rebaixar o usuário. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Transfere a propriedade do workspace
    /// </summary>
    [HttpPost("transferir-propriedade")]
    public async Task<ActionResult> TransferirPropriedade([FromBody] TransferirPropriedadeRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.TransferirPropriedadeAsync(
            request.IdWorkspace,
            request.IdNovoProprietario,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível transferir a propriedade. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Lista todos os usuários de um workspace
    /// </summary>
    [HttpGet("listar/{idWorkspace:guid}")]
    public async Task<ActionResult> ListarUsuarios(Guid idWorkspace)
    {
        var retorno = await _facade.ListarUsuariosDoWorkspaceAsync(idWorkspace);

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível listar os usuários. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Suspende o acesso de um usuário
    /// </summary>
    [HttpPost("suspender")]
    public async Task<ActionResult> SuspenderUsuario([FromBody] SuspenderUsuarioRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.SuspenderUsuarioAsync(
            request.IdWorkspace,
            request.IdUsuario,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível suspender o usuário. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Reativa o acesso de um usuário suspenso
    /// </summary>
    [HttpPost("reativar")]
    public async Task<ActionResult> ReativarUsuario([FromBody] ReativarUsuarioRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }

        var retorno = await _facade.ReativarUsuarioAsync(
            request.IdWorkspace,
            request.IdUsuario,
            request.IdUsuarioSolicitante
        );

        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível reativar o usuário. Tente novamente mais tarde!");
            return CustomResponse();
        }

        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    #endregion

    #region Fase 1.5 - Ativação de Conta

    /// <summary>
    /// Ativa a conta do usuário usando o token enviado por email
    /// </summary>
    [HttpPost("ativar-conta")]
    public async Task<ActionResult> AtivarConta([FromBody] AtivarContaRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }
        
        // Capturar IP do cliente para auditoria
        var ipOrigem = HttpContext.Connection.RemoteIpAddress?.ToString();
        
        var retorno = await _facade.AtivarContaAsync(request.Token, ipOrigem);
        
        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível ativar a conta. Tente novamente mais tarde!");
            return CustomResponse();
        }
        
        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Reenvia o token de ativação para o email do usuário
    /// </summary>
    [HttpPost("reenviar-token-ativacao")]
    public async Task<ActionResult> ReenviarTokenAtivacao([FromBody] ReenviarTokenAtivacaoRequest request)
    {
        if (!ModelState.IsValid)
        {
            AdicionarListaErros([.. ModelState.ToErrorList().Select(e => e.Message)]);
            return CustomResponse();
        }
        
        var retorno = await _facade.ReenviarTokenAtivacaoAsync(request.Email);
        
        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível reenviar o token. Tente novamente mais tarde!");
            return CustomResponse();
        }
        
        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    /// <summary>
    /// Verifica o status de ativação de uma conta
    /// </summary>
    [HttpGet("verificar-status-ativacao")]
    public async Task<ActionResult> VerificarStatusAtivacao(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            AdicionarErrosProcessamento("Email é obrigatório.");
            return CustomResponse();
        }
        
        var retorno = await _facade.VerificarStatusAtivacaoAsync(email);
        
        if (retorno is null)
        {
            AdicionarErrosProcessamento("Não foi possível verificar o status. Tente novamente mais tarde!");
            return CustomResponse();
        }
        
        AdicionarListaErros([.. retorno.Errors]);
        return CustomResponse(retorno.ResultObject);
    }

    #endregion
}