using Cepheus.Domain.Mantenimiento.Enum;
using MediatR;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesParada.SaveUnidadesParadaLote
{
    public record UnidadParadaLoteItem(
        string SubCentroCostoCode,
        decimal Horas,
        EstadoEquipo Estado,
        string PlantaAfectadaCode,
        string? FallaCode);

    /// <summary>
    /// Graba de una vez las paradas de una fecha (legacy: Logi_sp_AgregaMUnidad_Parada por cada fila). Todo o nada.
    ///   - Horas &gt; 0 y no existe registro: lo inserta. Si existe: lo actualiza (el último dato gana).
    ///   - Horas = 0 y no existe registro: no hace nada (igual que el SP legado).
    ///   - Horas = 0 y existe registro: lo elimina, porque dejar la parada anterior sería ignorar la corrección
    ///     (el SP legado simplemente no hacía nada y la parada vieja quedaba grabada).
    /// </summary>
    public record SaveUnidadesParadaLoteCommand(
        DateTime Fecha,
        List<UnidadParadaLoteItem> Items
    ) : IRequest<SaveUnidadesParadaLoteResult>;

    public record SaveUnidadesParadaLoteResult(int Insertados, int Actualizados, int Eliminados);
}
