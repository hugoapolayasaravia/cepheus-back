using MediatR;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesParada.GetCalendarioUnidadesParada
{
    /// <summary>Horas de parada de cada unidad día por día en un rango (máximo 62 días). Omitir centro/planta = todos.</summary>
    public class GetCalendarioUnidadesParadaQuery : IRequest<CalendarioUnidadesParadaResponse>
    {
        public string? CentroCostoCode { get; set; }
        public string? PlantaCode { get; set; }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
    }
}
