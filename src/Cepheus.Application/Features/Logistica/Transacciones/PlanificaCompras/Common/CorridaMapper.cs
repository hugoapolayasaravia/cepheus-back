using Cepheus.Domain.Logistica.Transacciones;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;

public static class CorridaMapper
{
    public static PlaniCorridaResponse ToResponse(PlaniCorrida c) => new(
        c.Id,
        c.PlantaCode,
        c.PeriodCode,
        c.NumeroProceso,
        c.FechaCierre,
        c.Estado.ToString(),
        c.FactorColchon,
        c.ArticulosProcesados,
        c.ArticulosConSugerencia,
        c.LineasSugeridas,
        c.ImporteTotalSugerido,
        c.FechaInicio,
        c.FechaFin,
        c.FechaFin.HasValue ? (int)Math.Round((c.FechaFin.Value - c.FechaInicio).TotalSeconds) : null,
        c.FiltroId,
        c.FiltroNombre,
        c.FiltroMetodo,
        c.CreatedBy);
}
