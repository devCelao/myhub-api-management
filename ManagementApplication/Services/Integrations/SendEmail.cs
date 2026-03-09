using IntegrationHandlers.Events.EmailsWorker;
using MessageBus.Interfaces;

namespace ManagementApplication.Services.Integrations;
/// <summary>
/// Interface para envio de emails
/// </summary>
public interface ISendEmail
{
    /// <summary>
    /// Emite email de ativação com token
    /// </summary>
    /// <param name="idUsuario">Id do usuário cadastrado</param>
    /// <param name="email">Email do usuário (único no sistema)</param>
    /// <param name="nome">Nome do usuário</param>
    /// <param name="token">Token para ativação de conta</param>
    /// <returns>Retorna se a integração foi emitida</returns>
    Task<bool> EmitirEmailAtivacao(Guid idUsuario, string email, string nome, string token);
}
public class SendEmail(IBusMessage bus) : ISendEmail
{
    private readonly IBusMessage _bus = bus;
    /// <summary>
    /// Envia email de ativação com token
    /// </summary>
    public async Task<bool> EmitirEmailAtivacao(Guid idUsuario, string email, string nome, string token)
    {
        var urlAtivacao = $"https://app.facimed.com/ativar-conta?token={token}";

        var request = new EmailBoasVindasEvent(assunto: "Ativação de Conta", isHtml: true)
        {
            Email = email,
            Nome = nome,
            TokenAtivacao = token,
            UrlAtivacao = urlAtivacao,
        };

        return await _bus.PublishAsync(message: request, topic: request.Topic);
    }
}
