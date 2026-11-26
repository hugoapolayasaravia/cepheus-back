using Cepheus.Domain.Mantenimiento.Enum;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesHorometro.GetCalendarioUnidadesHorometro
{
    public class CalendarioHorometroDia
    {
        public DateTime Fecha { get; set; }
        public decimal Horometro { get; set; }
        public EstadoEquipo Estado { get; set; }
    }

    public class CalendarioHorometroUnidad
    {
        public string SubCentroCostoCode { get; set; } = default!;
        public string SubCentroCostoName { get; set; } = default!;
        public bool IsActive { get; set; }
        public string PlantaCode { get; set; } = default!;
        /// <summary>Solo los días con registro (los demás no se devuelven).</summary>
        public List<CalendarioHorometroDia> Dias { get; set; } = new();
    }

    public class CalendarioUnidadesHorometroResponse
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public int Total { get; set; }
        public bool Truncado { get; set; }
        public List<CalendarioHorometroUnidad> Unidades { get; set; } = new();
    }
}
