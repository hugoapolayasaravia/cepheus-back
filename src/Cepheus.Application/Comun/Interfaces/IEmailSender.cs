using Cepheus.Application.Comun.Models;

namespace Cepheus.Application.Comun.Interfaces
{
    /// <summary>
    /// Envío de correos. La implementación (SMTP/Gmail) vive en Infrastructure.
    /// </summary>
    public interface IEmailSender
    {
        Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default);

        /// <summary>Envía a uno o varios destinatarios y con archivos adjuntos (p. ej. el PDF de una hoja de corte).</summary>
        Task SendAsync(
            IReadOnlyList<string> toEmails,
            string subject,
            string htmlBody,
            IReadOnlyList<EmailAttachment> attachments,
            CancellationToken cancellationToken = default);
    }
}
