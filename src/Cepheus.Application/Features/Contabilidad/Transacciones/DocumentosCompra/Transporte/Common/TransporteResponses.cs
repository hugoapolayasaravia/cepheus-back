namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.Common
{
    public class GuiaTransporteResponse
    {
        public string GuiaNumber { get; set; } = default!;
        public string PlantaCode { get; set; } = default!;
        public DateTime FechaEmision { get; set; }
        public string ClienteCode { get; set; } = default!;
        public string? ClienteName { get; set; }
        public string TransportistaCode { get; set; } = default!;
        public string Motivo { get; set; } = default!;
        public string Estado { get; set; } = default!;
    }
}
