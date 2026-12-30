using System.Globalization;
using Cepheus.Application.Comun.Interfaces;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common
{
    /// <summary>
    /// Arma las líneas del archivo de texto del depósito masivo de ventas (legacy ue_set_btn_crear de
    /// w_reg_detraccion). Cabecera (68): 'P' + RUC de la empresa (11) + razón social (35, a la derecha con espacios)
    /// + año (2) + lote (4) + total del lote en céntimos (15, ceros a la izquierda). Detalle (68): RUC del cliente
    /// (11) + literal fijo del legacy (23) + importe en céntimos (15) + "01" + 17 espacios.
    ///
    /// El literal que el legacy tenía escrito en la ventana es "000000000" + "009" + "00000317209" (9 ceros, tipo de
    /// bien y cuenta de detracciones de la empresa): ahora el tipo de bien y la cuenta salen de la configuración
    /// (Detraccion:VentaTipoBien y Detraccion:VentaCuenta), con esos mismos valores por defecto. Cambios frente al legacy: los importes se arman con
    /// céntimos exactos (el legacy dependía del formato "#############.##") y el RUC de cada cliente debe tener
    /// 11 dígitos, si no se avisa en vez de generar un archivo mal formado.
    /// </summary>
    public static class DetraccionVentaArchivoBuilder
    {
        public const int NameLength = 35;
        public const int AmountLength = 15;
        private const string Zeros = "000000000";

        public static List<string> BuildLines(
            string year,
            string lot,
            decimal total,
            IReadOnlyList<(string DocumentNumber, string Ruc, decimal Amount)> documents,
            IDetraccionSettings settings)
        {
            var ruc = settings.AdquirienteRuc?.Trim() ?? string.Empty;

            if (ruc.Length != 11 || !ruc.All(char.IsDigit))
            {
                throw new InvalidOperationException(
                    "Detraccion:AdquirienteRuc debe tener 11 dígitos. Configúrelo en appsettings.");
            }

            var name = settings.AdquirienteName?.Trim() ?? string.Empty;

            if (name.Length == 0)
            {
                throw new InvalidOperationException(
                    "Falta configurar Detraccion:AdquirienteName (razón social) en appsettings.");
            }

            if (name.Length > NameLength)
            {
                name = name[..NameLength];
            }

            var tipoBien = settings.VentaTipoBien?.Trim() ?? string.Empty;
            if (tipoBien.Length != 3 || !tipoBien.All(char.IsDigit))
            {
                throw new InvalidOperationException(
                    "Detraccion:VentaTipoBien debe tener 3 dígitos. Configúrelo en appsettings.");
            }

            var cuenta = settings.VentaCuenta?.Trim() ?? string.Empty;
            if (cuenta.Length != 11 || !cuenta.All(char.IsDigit))
            {
                throw new InvalidOperationException(
                    "Detraccion:VentaCuenta debe tener 11 dígitos. Configúrelo en appsettings.");
            }

            var invalid = documents
                .Where(d => d.Ruc.Length != 11 || !d.Ruc.All(char.IsDigit))
                .Select(d => d.DocumentNumber)
                .ToList();

            if (invalid.Count > 0)
            {
                throw new InvalidOperationException(
                    "El RUC del cliente debe tener 11 dígitos. Revise las facturas: " + string.Join(", ", invalid) + ".");
            }

            var lines = new List<string>
            {
                "P" + ruc + name.PadRight(NameLength) + year[^2..] + lot + Amount(total)
            };

            foreach (var d in documents)
            {
                lines.Add(d.Ruc + Zeros + tipoBien + cuenta + Amount(d.Amount) + "01" + new string(' ', 17));
            }

            return lines;
        }

        private static string Amount(decimal value)
        {
            var cents = (long)Math.Round(value * 100m, 0, MidpointRounding.AwayFromZero);
            var text = cents.ToString(CultureInfo.InvariantCulture).PadLeft(AmountLength, '0');

            if (text.Length > AmountLength)
            {
                throw new InvalidOperationException("Un importe excede el largo permitido por el archivo de depósito.");
            }

            return text;
        }
    }
}
