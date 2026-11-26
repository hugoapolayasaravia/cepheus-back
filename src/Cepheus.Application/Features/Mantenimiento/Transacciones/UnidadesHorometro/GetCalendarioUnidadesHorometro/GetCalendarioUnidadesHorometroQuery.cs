using MediatR;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesHorometro.GetCalendarioUnidadesHorometro
{
    /// <summary>
    /// Legacy Man_sp_Listado_Equipos_Horometro_Calendario: horómetro de cada unidad día por día en un rango
    /// (máximo 62 días). Omitir centro/planta = todos.
    /// </summary>
    public class GetCalendarioUnidadesHorometroQuery : IRequest<CalendarioUnidadesHorometroResponse>
    {
        public string? CentroCostoCode { get; set; }
        public string? PlantaCode { get; set; }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
    }
}
