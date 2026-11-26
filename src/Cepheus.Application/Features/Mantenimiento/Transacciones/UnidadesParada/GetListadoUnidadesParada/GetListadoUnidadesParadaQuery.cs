using Cepheus.Domain.Mantenimiento.Enum;
using MediatR;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesParada.GetListadoUnidadesParada
{
    /// <summary>
    /// Legacy Logi_sp_Listado_SCcosto_PlantaAfectada_Parada_de_Equipos: todas las unidades (Unidad_SN = 'S') de un
    /// centro de costo y planta, con la parada de la fecha (LEFT JOIN a MUnidad_Parada). Omitir centro/planta/estado = todos.
    /// </summary>
    public class GetListadoUnidadesParadaQuery : IRequest<UnidadesParadaListadoResponse>
    {
        public string? CentroCostoCode { get; set; }
        public string? PlantaCode { get; set; }
        public EstadoEquipo? Estado { get; set; }
        public DateTime Fecha { get; set; }
    }
}
