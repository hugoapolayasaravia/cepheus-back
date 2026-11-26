using Cepheus.Domain.Mantenimiento.Enum;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesParada.GetCalendarioUnidadesParada
{
    public class CalendarioParadaDia
    {
        public DateTime Fecha { get; set; }
        public decimal Horas { get; set; }
        public EstadoEquipo Estado { get; set; }
        public string? FallaCode { get; set; }
    }

    public class CalendarioParadaUnidad
    {
        public string SubCentroCostoCode { get; set; } = default!;
        public string SubCentroCostoName { get; set; } = default!;
        public bool IsActive { get; set; }
        public string PlantaCode { get; set; } = default!;
        /// <summary>Solo los días con parada registrada (los demás no se devuelven).</summary>
        public List<CalendarioParadaDia> Dias { get; set; } = new();
    }

    public class CalendarioUnidadesParadaResponse
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public int Total { get; set; }
        public bool Truncado { get; set; }
        public List<CalendarioParadaUnidad> Unidades { get; set; } = new();
    }
}
