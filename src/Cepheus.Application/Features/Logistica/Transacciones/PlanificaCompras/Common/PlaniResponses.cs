namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;

public sealed record PlaniMensajeResponse(string Mensaje);

public sealed record PlaniCorridaResponse(
    int Id,
    string PlantaCode,
    string PeriodCode,
    string NumeroProceso,
    DateTime FechaCierre,
    string Estado,
    decimal FactorColchon,
    int? ArticulosProcesados,
    int? ArticulosConSugerencia,
    int? LineasSugeridas,
    decimal? ImporteTotalSugerido,
    DateTime FechaInicio,
    DateTime? FechaFin,
    int? DuracionSegundos,
    int? FiltroId,
    string? FiltroNombre,
    string? FiltroMetodo,
    string? CreadaPor);

public sealed record PlaniFiltroResponse(
    int Id,
    string PlantaCode,
    string Nombre,
    string? Metodo,
    string? Abc,
    string? Familia,
    string? SubFamilia,
    string? Proveedor,
    string? FamiliaExcluir,
    string? SubFamiliaExcluir,
    string? ArticuloDesde,
    string? ArticuloHasta,
    bool ConConsumo,
    bool ConStock,
    bool ConCompra,
    bool TodosActivos,
    bool IsActive,
    DateTime CreatedAt,
    string? CreatedBy);
