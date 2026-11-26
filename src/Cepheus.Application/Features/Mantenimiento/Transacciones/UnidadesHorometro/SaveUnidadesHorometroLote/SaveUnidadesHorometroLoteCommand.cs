using Cepheus.Domain.Mantenimiento.Enum;
using MediatR;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesHorometro.SaveUnidadesHorometroLote
{
    public record UnidadHorometroLoteItem(
        string SubCentroCostoCode,
        decimal Horometro,
        EstadoEquipo Estado,
        string PlantaAfectadaCode,
        string? EquipoCode);

    /// <summary>
    /// Graba de una vez los horómetros de una fecha (legacy: Logi_sp_AgregaMUnidad_Horometro por cada fila, que
    /// inserta si no existe y actualiza si existe). Todo o nada, en una sola transacción.
    /// </summary>
    public record SaveUnidadesHorometroLoteCommand(
        DateTime Fecha,
        List<UnidadHorometroLoteItem> Items
    ) : IRequest<SaveUnidadesHorometroLoteResult>;

    public record SaveUnidadesHorometroLoteResult(int Insertados, int Actualizados);
}
