using System.Net;
using System.Net.Mail;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.EnviarCorreoHojaCorte;

/// <summary>
/// Opción «Correo» del sistema anterior (ges_sp_envia_correo, flag 05), ahora con el PDF de la hoja de corte adjunto.
/// Igual que antes, solo se envía una hoja en estado Pendiente.
/// </summary>
public sealed class EnviarCorreoHojaCorteCommandHandler : IRequestHandler<EnviarCorreoHojaCorteCommand, EnviarCorreoHojaCorteResult>
{
    private readonly IUnitOfWork _uow;
    private readonly IEmailSender _email;
    private readonly IHojaCortePdfBuilder _pdf;

    public EnviarCorreoHojaCorteCommandHandler(IUnitOfWork uow, IEmailSender email, IHojaCortePdfBuilder pdf)
    {
        _uow = uow;
        _email = email;
        _pdf = pdf;
    }

    public async Task<EnviarCorreoHojaCorteResult> Handle(EnviarCorreoHojaCorteCommand request, CancellationToken ct)
    {
        var year = HojaCorteRules.Normalize(request.Year);
        var code = HojaCorteRules.NormalizeCode(request.Code);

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

        var hoja = await HojaCorteReader.GetAsync(_uow, year, code, ct);

        if (hoja.Status != EstadoHojaCorte.Pendiente)
        {
            throw new InvalidOperationException("Solo se puede enviar por correo una Hoja de Corte en estado Pendiente.");
        }

        var pdf = _pdf.Build(hoja);
        var adjunto = new EmailAttachment($"HojaCorte_{hoja.Year}-{hoja.Code}.pdf", "application/pdf", pdf);

        var cuerpo = WebUtility.HtmlEncode(request.Request.Body ?? string.Empty).Replace("\r\n", "\n").Replace("\n", "<br/>");

        await _email.SendAsync(destinatarios, request.Request.Subject.Trim(), $"<div style=\"font-family:Arial,sans-serif;font-size:13px\">{cuerpo}</div>", new[] { adjunto }, ct);

        return new EnviarCorreoHojaCorteResult(true);
    }
}
