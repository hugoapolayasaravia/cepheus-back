using System.Net;
using System.Net.Mail;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.Common;
using Cepheus.Domain.Logistica.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.EnviarCorreoOrdenCompra
{
    /// <summary>
    /// Envía la orden de compra (PDF adjunto) al proveedor. Solo una orden aprobada (o ya en entrega/cerrada).
    /// Deja registrado cuándo, quién y a qué correos se envió; reenviar está permitido.
    /// </summary>
    public class EnviarCorreoOrdenCompraCommandHandler : IRequestHandler<EnviarCorreoOrdenCompraCommand, OrdenCompraResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly IEmailSender _email;
        private readonly IOrdenCompraPdfBuilder _pdf;
        private readonly ICurrentUserService _currentUser;

        public EnviarCorreoOrdenCompraCommandHandler(IUnitOfWork uow, IEmailSender email, IOrdenCompraPdfBuilder pdf, ICurrentUserService currentUser)
        {
            _uow = uow;
            _email = email;
            _pdf = pdf;
            _currentUser = currentUser;
        }

        public async Task<OrdenCompraResponse> Handle(EnviarCorreoOrdenCompraCommand request, CancellationToken ct)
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

            var orden = await _uow.Logistica.Transacciones.OrdenesCompra.Query()
                .Include(o => o.Detalles)
                .FirstOrDefaultAsync(o => o.PlantaCode == plantaCode && o.Code == code, ct);

            if (orden is null)
            {
                throw new KeyNotFoundException($"Orden de Compra {plantaCode}/{code} no encontrada.");
            }

            if (orden.Estado is EstadoOrdenCompra.Pendiente or EstadoOrdenCompra.Anulado)
            {
                throw new InvalidOperationException("Solo se puede enviar al proveedor una Orden de Compra aprobada.");
            }

            var impresion = await OrdenCompraImpresionReader.GetAsync(_uow, plantaCode, code, ct);
            var adjunto = new EmailAttachment($"OrdenCompra_{orden.PlantaCode}-{orden.Code}.pdf", "application/pdf", _pdf.Build(impresion));
            var cuerpo = WebUtility.HtmlEncode(request.Request.Body ?? string.Empty).Replace("\r\n", "\n").Replace("\n", "<br/>");

            await _email.SendAsync(destinatarios, request.Request.Subject.Trim(), $"<div style=\"font-family:Arial,sans-serif;font-size:13px\">{cuerpo}</div>", new[] { adjunto }, ct);

            orden.EnviarCorreoProveedor = true;
            orden.CorreoEnviadoAt = DateTime.Now;
            orden.CorreoEnviadoPor = _currentUser.FullName ?? _currentUser.Login;
            orden.CorreoEnviadoA = string.Join("; ", destinatarios);
            if (orden.CorreoEnviadoA.Length > 500) orden.CorreoEnviadoA = orden.CorreoEnviadoA[..500];

            await _uow.SaveChangesAsync(ct);

            return OrdenCompraMapper.Map(orden);
        }
    }
}
