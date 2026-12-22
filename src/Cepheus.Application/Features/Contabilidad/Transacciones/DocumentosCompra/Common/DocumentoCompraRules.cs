namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common
{
    public static class DocumentoCompraRules
    {
        /// <summary>Moneda base (soles): no requiere tipo de cambio.</summary>
        public const string MonedaSoles = "PEN";

        /// <summary>Boleta de venta: su importe completo se registra como No Gravable (legacy: tipo 03).</summary>
        public const string ComprobanteBoleta = "03";

        /// <summary>Forma de pago de fecha libre: el vencimiento se digita (legacy: Codigo_pgc = '10').</summary>
        public const string FormaPagoFechaLibre = "10";

        public static bool EsNotaCreditoDebito(string? comprobante)
        {
            var c = comprobante?.Trim();
            return c == "07" || c == "08";
        }
    }
}
