using Cepheus.Application.Comun.Interfaces;
using Cepheus.Domain.Facturacion.Transacciones;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common
{
    /// <summary>
    /// Correos del flujo de cotizaciones (legacy: ges_sp_Envia_email_cotizacion y ges_sp_Envia_email_cotizacion_rpta).
    /// Los destinatarios son los originales de los procedimientos almacenados.
    ///
    /// MODO PRUEBA: mientras <see cref="ModoPrueba"/> sea true, NINGÚN correo sale a los destinatarios reales:
    /// se envía solo al correo del usuario que ejecuta la acción, indicando a quiénes se enviaría.
    /// Para producción cambiar a false (y confirmar las listas de abajo).
    /// </summary>
    internal static class CotizacionCorreo
    {
        public const bool ModoPrueba = true;

        private static readonly string[] SacVentas = { "sac@firth.com.pe" };
        private static readonly string[] PtConDescuento = { "sac@firth.com.pe", "gtavara@firth.com.pe", "bcepeda@firth.com.pe", "erodriguez@firth.com.pe" };
        private static readonly string[] PtSinDescuento = { "sac@firth.com.pe", "gtavara@firth.com.pe", "erodriguez@firth.com.pe" };
        private static readonly string[] TerminadaPt = { "tmazuelos@firth.com.pe" };
        private static readonly string[] TerminadaOtros = { "sqlmail@firth.com.pe" };

        /// <summary>Aviso «terminada, para su visto bueno» (se envía al bloquear).</summary>
        public static Task<bool> EnviarTerminadaAsync(IEmailSender email, ICurrentUserService user, Cotizacion c, CancellationToken ct)
        {
            var destinos = c.NegocioCode == "PT" ? TerminadaPt : TerminadaOtros;
            var asunto = $"Cotización {c.ClientName} | {c.NegocioCode} {c.Year} {c.Month} {c.Code} | Terminada para su visto bueno";
            var cuerpo = $"La cotización {c.Code} ({c.NegocioCode}) del cliente {c.ClientName} ha sido terminada y está lista para su visto bueno.";
            return EnviarAsync(email, user, destinos, asunto, cuerpo, ct);
        }

        /// <summary>Respuesta del visado (Aprobado / Observado / Rechazado) al ejecutivo y al área de ventas.</summary>
        public static Task<bool> EnviarVisadoAsync(IEmailSender email, ICurrentUserService user, Cotizacion c, string? vendedorEmail, CancellationToken ct)
        {
            var destinos = (c.NegocioCode == "PT" ? (c.Discount > 0 ? PtConDescuento : PtSinDescuento) : SacVentas).ToList();
            if (!string.IsNullOrWhiteSpace(vendedorEmail)) destinos.Add(vendedorEmail.Trim());
            var estado = c.ApprovalIndicator switch { "A" => "Aprobado", "O" => "Observado", "R" => "Rechazado", _ => "Visado" };
            var asunto = $"Cotización {c.ClientName} | {c.NegocioCode} {c.Year} {c.Month} {c.Code} | {estado}";
            var cuerpo = $"La cotización {c.Code} que realizó mediante el sistema ha sido {estado}."
                       + (string.IsNullOrWhiteSpace(c.ApprovalNote) ? "" : $"<br/>Observación: {System.Net.WebUtility.HtmlEncode(c.ApprovalNote)}")
                       + "<br/>Verificar la cotización en el sistema.";
            return EnviarAsync(email, user, destinos, asunto, cuerpo, ct);
        }

        /// <summary>Observa de Pretensado (ges_sp_Envia_email_cotizacion_observacion). Etapa 1 = paraliza, 2 = absuelta, 3 = reanuda.</summary>
        public static Task<bool> EnviarObservaAsync(IEmailSender email, ICurrentUserService user, Cotizacion c, int etapa, string? vendedorNombre, CancellationToken ct)
        {
            // El legacy no define destinatarios para la etapa 3 (el correo no sale); se usan los de las etapas 1 y 2.
            var destinos = etapa switch
            {
                1 => new[] { "lmaximiliano@firth.com.pe", "wmelgar@firth.com.pe" },
                2 => new[] { "ctapia@firth.com.pe", "gtavara@firth.com.pe" },
                _ => new[] { "lmaximiliano@firth.com.pe", "wmelgar@firth.com.pe", "ctapia@firth.com.pe", "gtavara@firth.com.pe" }
            };
            var texto = etapa switch { 1 => "se envía para su observación", 2 => "absolvió su observación", _ => "reanuda la cotización" };
            Func<string?, string?> enc = System.Net.WebUtility.HtmlEncode;
            var cuerpo = $"La cotización {c.Code} que se realizó mediante el sistema con fecha {c.Date:dd/MM/yyyy} {texto}."
                       + $"<br/>Cliente --&gt; {enc(c.ClientName)}<br/>Obra --&gt; {enc(c.WorkName)}<br/>Ejecutivo --&gt; {enc(vendedorNombre ?? c.VendedorCode)}"
                       + $"<br/>Cotizador (Paraliza) --&gt; {enc(c.ParalyzedBy ?? "")}<br/>Observación (Paraliza) --&gt; {enc(c.ParalyzedNote ?? "")}";
            return EnviarAsync(email, user, destinos, " Cotización <Pretensado> ", cuerpo, ct);
        }

        /// <summary>Datos referenciales de la obra (ges_sp_Envia_email_cotizacion_pt).</summary>
        public static Task<bool> EnviarReferenciaAsync(IEmailSender email, ICurrentUserService user, Cotizacion c, string? vendedorEmail, string? vendedorNombre, string? tecnico, string? sistemaLosa, string? alturas, CancellationToken ct)
        {
            var destinos = new List<string> { "gtavara@firth.com.pe", "lmaximiliano@firth.com.pe", "erodriguez@firth.com.pe" };
            if (!string.IsNullOrWhiteSpace(vendedorEmail)) destinos.Add(vendedorEmail.Trim());
            Func<string?, string?> enc = System.Net.WebUtility.HtmlEncode;
            var cuerpo = $"La cotización {c.Code} que realizó mediante el sistema con fecha {c.Date:dd/MM/yyyy}"
                       + $"<br/>Cliente --&gt; {enc(c.ClientName)}<br/>Obra --&gt; {enc(c.WorkName)}<br/>Dirección --&gt; {enc(c.RefAddress ?? "")}"
                       + $"<br/>Contacto --&gt; {enc(c.RefContact ?? "")}<br/>Teléfono --&gt; {enc(c.RefPhone ?? "")}<br/>Fecha de visita --&gt; {c.RefVisitDate:dd/MM/yyyy HH:mm}"
                       + $"<br/>Ejecutivo --&gt; {enc(vendedorNombre ?? c.VendedorCode)}<br/>Técnico --&gt; {enc(tecnico ?? "")}<br/>Sistema de losa --&gt; {enc(sistemaLosa ?? "")}"
                       + $"<br/>Proyectista --&gt; {enc(c.ProjectDesigner ?? "")}<br/>Observaciones --&gt; {enc(c.RefNote ?? "")}"
                       + (string.IsNullOrWhiteSpace(alturas) ? "" : $"<br/>Altura de losa --&gt; {enc(alturas)}");
            return EnviarAsync(email, user, destinos, " Cotización <Pretensado> ", cuerpo, ct);
        }

        private static async Task<bool> EnviarAsync(
            IEmailSender email, ICurrentUserService user, IEnumerable<string> reales, string asunto, string cuerpo, CancellationToken ct)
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
                await email.SendAsync(lista, asunto, html, Array.Empty<Cepheus.Application.Comun.Models.EmailAttachment>(), ct);
                return true;
            }
            catch
            {
                // El correo es de apoyo: si falla no se revierte la operación.
                return false;
            }
        }
    }
}
