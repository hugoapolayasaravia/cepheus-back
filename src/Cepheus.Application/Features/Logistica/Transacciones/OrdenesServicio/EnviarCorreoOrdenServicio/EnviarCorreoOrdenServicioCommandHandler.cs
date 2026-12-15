using System.Net;
using System.Net.Mail;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.Common;
using Cepheus.Domain.Logistica.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.EnviarCorreoOrdenServicio
{
    /// <summary>
    /// Envía la orden de servicio (PDF adjunto) al proveedor. Solo una orden aprobada (o ya procesada/cerrada).
    /// Deja registrado cuándo, quién y a qué correos se envió; reenviar está permitido.
    /// </summary>
    public class EnviarCorreoOrdenServicioCommandHandler : IRequestHandler<EnviarCorreoOrdenServicioCommand, OrdenServicioResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly IEmailSender _email;
        private readonly IOrdenServicioPdfBuilder _pdf;
        private readonly ICurrentUserService _currentUser;

        public EnviarCorreoOrdenServicioCommandHandler(IUnitOfWork uow, IEmailSender email, IOrdenServicioPdfBuilder pdf, ICurrentUserService currentUser)
        {
            _uow = uow;
            _email = email;
            _pdf = pdf;
            _currentUser = currentUser;
        }

        public async Task<OrdenServicioResponse> Handle(EnviarCorreoOrdenServicioCommand request, CancellationToken ct)
        {
            var plantaCode = request.PlantaCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();

            var destinatarios = (request.Request.To ?? string.Empty)
                .Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            if (destinatarios.Count == 0)
            {
                throw new InvalidOperationException("Ingrese al menos un correo destinatario.");
            }

            foreach (var d in destinatarios)
            {
                if (!MailAddress.TryCreate(d, out _))
                {
                    throw new InvalidOperationException($"El correo «{d}» no es válido.");
                }
            }

            if (string.IsNullOrWhiteSpace(request.Request.Subject))
            {
                throw new InvalidOperationException("Ingrese el asunto del correo.");
            }

            var orden = await _uow.Logistica.Transacciones.OrdenesServicio.Query()
                .FirstOrDefaultAsync(o => o.PlantaCode == plantaCode && o.Code == code, ct);

            if (orden is null)
            {
                throw new KeyNotFoundException($"La Orden de Servicio {plantaCode}/{code} no existe.");
            }

            if (orden.Estado is EstadoOrdenServicio.Pendiente or EstadoOrdenServicio.Anulado)
            {
                throw new InvalidOperationException("Solo se puede enviar al proveedor una Orden de Servicio aprobada.");
            }

            var impresion = await OrdenServicioImpresionReader.GetAsync(_uow, plantaCode, code, ct);
            var adjunto = new EmailAttachment($"OrdenServicio_{orden.PlantaCode}-{orden.Code}.pdf", "application/pdf", _pdf.Build(impresion));
            var cuerpo = WebUtility.HtmlEncode(request.Request.Body ?? string.Empty).Replace("\r\n", "\n").Replace("\n", "<br/>");

            await _email.SendAsync(destinatarios, request.Request.Subject.Trim(), $"<div style=\"font-family:Arial,sans-serif;font-size:13px\">{cuerpo}</div>", new[] { adjunto }, ct);

            orden.CorreoEnviadoAt = DateTime.Now;
            orden.CorreoEnviadoPor = _currentUser.FullName ?? _currentUser.Login;
            orden.CorreoEnviadoA = string.Join("; ", destinatarios);
            if (orden.CorreoEnviadoA.Length > 500) orden.CorreoEnviadoA = orden.CorreoEnviadoA[..500];

            await _uow.SaveChangesAsync(ct);

            return await OrdenServicioReader.GetAsync(_uow, plantaCode, code, ct);
        }
    }
}
