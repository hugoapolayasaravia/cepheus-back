using Cepheus.Domain.Mantenimiento.Enum;
using MediatR;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesHorometro.GetListadoUnidadesHorometro
{
    /// <summary>
    /// Legacy Logi_sp_Listado_SCcosto_PlantaAfectada: todas las unidades (Unidad_SN = 'S') de un centro de costo y
    /// planta, con el horómetro de la fecha (LEFT JOIN a MUnidad_Horometro). Omitir centro/planta/estado = todos.
    /// </summary>
    public class GetListadoUnidadesHorometroQuery : IRequest<UnidadesHorometroListadoResponse>
    {
        public string? CentroCostoCode { get; set; }
        public string? PlantaCode { get; set; }
        public EstadoEquipo? Estado { get; set; }
        public DateTime Fecha { get; set; }
    }
}
