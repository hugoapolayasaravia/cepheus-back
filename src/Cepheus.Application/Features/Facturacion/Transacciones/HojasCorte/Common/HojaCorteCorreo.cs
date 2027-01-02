using System.Net;
using System.Text;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Domain.Facturacion.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.Common;

/// <summary>
/// Correos de la Hoja de Corte del sistema anterior, con los destinatarios originales de los procedimientos:
///  - ges_sp_Envia_email_hc_valida: una vigueta supera 7,5 ml (se envía al grabar).
///  - ges_sp_Envia_email_hc_modifica_no: la hoja se deja como NO modificable (PCP la ingresó, crear O.T.), con el PDF adjunto.
///
/// MODO PRUEBA: mientras <see cref="ModoPrueba"/> sea true, NINGÚN correo sale a los destinatarios reales: se envía solo al
/// correo del usuario que graba, indicando a quiénes se enviaría. Para producción cambiar a false.
/// El servicio de correo solo tiene «Para»: los CC del sistema anterior se agregan como destinatarios.
/// </summary>
internal static class HojaCorteCorreo
{
    public const bool ModoPrueba = true;

    /// <summary>Longitud (ml) por encima de la cual el sistema anterior avisaba (ue_correo).</summary>
    public const decimal LongitudMaxima = 7.5m;

    private static readonly string[] DestinoLongitud = { "lmendez@firth.com.pe" };
    private static readonly string[] Sac = { "sac@firth.com.pe" };
    private static readonly string[] ConCopiaBloqueo = { "tecnicos@firth.com.pe", "lmaximiliano@firth.com.pe", "PCP.PCONCRETO@firth.com.pe", "mmurga@firth.com.pe" };
    private static readonly string[] Oculta = { "sqlmail@firth.com.pe" };

    /// <summary>Correos de técnicos definidos a mano en ges_sp_Envia_email_hc_modifica_no (por código de trabajador).</summary>
    private static readonly Dictionary<string, string> CorreoTecnico = new()
    {
        ["00014"] = "eportella@firth.com.pe", ["00026"] = "gestrada@firth.com.pe", ["00029"] = "slam@firth.com.pe",
        ["00044"] = "rcabrera@firth.com.pe", ["00045"] = "fnanez@firth.com.pe", ["00046"] = "jsosa@firth.com.pe",
        ["00529"] = "aonofre@firth.com.pe", ["01031"] = "jmaldonado@firth.com.pe", ["01116"] = "lpadilla@firth.com.pe",
        ["00676"] = "lyupanqui@firth.com.pe", ["01145"] = "mchuco@firth.com.pe", ["01449"] = "dsalvatierra@firth.com.pe",
        ["01962"] = "rminaya@firth.com.pe"
    };

    public static bool SuperaLongitud(HojaCorteResponse hc) => hc.Viguetas.Any(v => v.Length > LongitudMaxima);

    /// <summary>Aviso «Ha superado la cantidad de 7,5 ml en una de sus Series».</summary>
    public static Task<bool> AvisarLongitudAsync(IEmailSender email, ICurrentUserService user, HojaCorteResponse hc, CancellationToken ct)
    {
        var cuerpo = $"La Hoja de Corte {hc.Year} - {hc.Code} que se realizó mediante el sistema<br/><br/>"
                   + "Ha superado la cantidad de 7,5 ml en una de sus Series. Favor de Verificar<br/><br/>Administrador de Correo Firth Industries Perú";
        return EnviarAsync(email, user, DestinoLongitud, "Cambio de Hoja de Corte ", cuerpo, null, ct);
    }

    /// <summary>Aviso «Ha sido ingresada por PCP. Crear O.T.» cuando la hoja queda como NO modificable.</summary>
    public static async Task<bool> AvisarBloqueoAsync(
        IUnitOfWork uow, IEmailSender email, ICurrentUserService user, IHojaCortePdfBuilder pdf, HojaCorteResponse hc, CancellationToken ct)
    {
        try
        {
            var correoVendedor = await uow.Facturacion.Maestros.Vendedores.Query().AsNoTracking()
                .Where(v => v.Code == hc.VendedorCode).Select(v => v.Email).FirstOrDefaultAsync(ct);
            string? correoTecnico = null;
            if (CorreoTecnico.TryGetValue(hc.TecnicoCode, out var fijo))
            {
                correoTecnico = fijo;
            }
            else
            {
                correoTecnico = await uow.Rrhh.Maestros.Trabajadores.Query().AsNoTracking()
                    .Where(t => t.Code == hc.TecnicoCode).Select(t => t.Email).FirstOrDefaultAsync(ct);
            }

            var para = new List<string>(Sac);
            if (!string.IsNullOrWhiteSpace(correoVendedor)) para.Add(correoVendedor.Trim());
            if (!string.IsNullOrWhiteSpace(correoTecnico)) para.Add(correoTecnico.Trim());
            para.AddRange(ConCopiaBloqueo);
            para.AddRange(Oculta);

            var asunto = $"HC {hc.Year} - {hc.Code} <Cliente> {hc.ClientName} <Obra> {hc.WorkName} <Piso>{hc.Floor} <Sector> {hc.Sector}";
            var adjunto = new EmailAttachment($"HojaCorte_{hc.Year}-{hc.Code}.pdf", "application/pdf", pdf.Build(hc));
            return await EnviarAsync(email, user, para, asunto, CuerpoBloqueo(hc), new[] { adjunto }, ct);
        }
        catch
        {
            // El correo es de apoyo: si falla no se revierte la operación.
            return false;
        }
    }

    private static string CuerpoBloqueo(HojaCorteResponse hc)
    {
        static string E(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);
        var sb = new StringBuilder();
        sb.Append($"La Hoja de Corte {hc.Year}-{hc.Code} que se realizó mediante el sistema<br/><br/>con Fecha : {hc.Date:yyyy.MM.dd}<br/><br/>");
        sb.Append($"Cliente &nbsp;&nbsp;--&gt; {E(hc.ClientName)}<br/>Obra &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--&gt; {E(hc.WorkName)}<br/>Ejecutivo --&gt; {E(hc.VendedorName)}<br/><br/>");
        sb.Append($"Piso &nbsp;&nbsp;--&gt; {E(hc.Floor)}<br/>Sector --&gt; {E(hc.Sector)}<br/>");
        sb.Append($"Fecha posible Desp. Viguetas Cli &nbsp;--&gt; {hc.ClientViguetaDispatchDate:dd/MM/yyyy HH:mm}<br/>");
        sb.Append($"Fecha posible Desp. Bovedillas Cli --&gt; {hc.ClientBovedillaDispatchDate:dd/MM/yyyy HH:mm}<br/><br/>");
        sb.Append("Ha sido Ingresada por PCP. Crear O.T.<br/>");

        var bov = hc.Bovedillas.GroupBy(d => new { d.ProductoCode, d.ProductoName }).OrderBy(g => g.Key.ProductoCode).ToList();
        if (bov.Count > 0)
        {
            sb.Append("<br/><b>BOVEDILLAS</b><br/><table cellpadding=\"2\" style=\"font-size:13px\">");
            foreach (var g in bov)
                sb.Append($"<tr><td>{E(g.Key.ProductoCode)}</td><td>{E(g.Key.ProductoName)}</td><td align=\"right\">{g.Sum(d => d.Quantity):0.##}</td></tr>");
            sb.Append("</table>");
        }
        var vig = hc.Viguetas.GroupBy(d => new { d.ProductoCode, d.ProductoName }).OrderBy(g => g.Key.ProductoCode).ToList();
        if (vig.Count > 0)
        {
            sb.Append("<br/><b>CONSOLIDADO DE VIGUETAS</b><br/><table cellpadding=\"2\" style=\"font-size:13px\"><tr><td></td><td></td><td align=\"right\"><b>CANTIDAD</b></td><td align=\"right\"><b>TOTAL</b></td></tr>");
            foreach (var g in vig)
                sb.Append($"<tr><td>{E(g.Key.ProductoCode)}</td><td>{E(g.Key.ProductoName)}</td><td align=\"right\">{g.Sum(d => d.Quantity):0.##}</td><td align=\"right\">{g.Sum(d => Math.Round((d.Length ?? 0m) * d.Quantity, 2)):0.00}</td></tr>");
            sb.Append("</table>");
        }

        var motivo = hc.Motivo switch
        {
            MotivoHojaCorte.Caducidad => "CADUCIDAD",
            MotivoHojaCorte.ModificacionMedidas => "MOD. MEDIDAS",
            MotivoHojaCorte.ModificacionCantidades => "MOD. CANTIDADES",
            _ => string.Empty
        };
        var producto = hc.ProductType switch
        {
            TipoProductoHojaCorte.Vigueta => "VIGUETAS",
            TipoProductoHojaCorte.Bovedilla => "BOVEDILLAS",
            TipoProductoHojaCorte.ViguetaYBovedilla => "VIGUETA & BOVEDILLA",
            _ => string.Empty
        };
        sb.Append($"<br/><br/>Tipo &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;{E(hc.TipoHojaCorteName)}<br/>Motivo &nbsp;&nbsp;&nbsp;&nbsp;{E(motivo)}<br/>");
        sb.Append($"Estado Doc {(string.IsNullOrWhiteSpace(hc.OrdenTrabajoCode) ? "NO EMITIDA" : "O.T. " + E(hc.OrdenTrabajoCode))}<br/>Producto &nbsp;&nbsp;{producto}<br/>");
        if (!string.IsNullOrWhiteSpace(hc.ParentCode) && !string.Equals(hc.TipoHojaCorteName, "ADICIONAL", StringComparison.OrdinalIgnoreCase))
            sb.Append($"<br/>LA HC {hc.ParentYear} {hc.ParentCode} Queda anulada por la HC {hc.Year} {hc.Code}<br/>");
        sb.Append("<br/>Administrador de Correo Firth Industries Perú");
        return sb.ToString();
    }

    private static async Task<bool> EnviarAsync(
        IEmailSender email, ICurrentUserService user, IEnumerable<string> reales, string asunto, string cuerpo,
        IReadOnlyList<EmailAttachment>? adjuntos, CancellationToken ct)
    {
        try
        {
            var lista = reales.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var cuerpoHtml = cuerpo;
            if (ModoPrueba)
            {
                if (string.IsNullOrWhiteSpace(user.Email)) return false;
                cuerpoHtml = $"<p><b>[PRUEBA]</b> En producción se enviaría a: {string.Join("; ", lista)}</p>" + cuerpo;
                lista = new List<string> { user.Email! };
                asunto = "[PRUEBA] " + asunto;
            }
            var html = $"<div style=\"font-family:Arial,sans-serif;font-size:13px\">{cuerpoHtml}</div>";
            await email.SendAsync(lista, asunto, html, adjuntos ?? Array.Empty<EmailAttachment>(), ct);
            return true;
        }
        catch
        {
            // El correo es de apoyo: si falla no se revierte la operación.
            return false;
        }
    }
}
