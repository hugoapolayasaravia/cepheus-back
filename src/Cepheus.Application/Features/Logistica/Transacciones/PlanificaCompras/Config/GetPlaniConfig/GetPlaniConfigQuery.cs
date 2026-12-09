using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Config.GetPlaniConfig;

/// <summary>Parámetros de configuración de la planificación (pln_config).</summary>
public sealed record GetPlaniConfigQuery : IRequest<IReadOnlyList<PlaniConfigResponse>>;

public sealed record PlaniConfigResponse(
    string Code,
    string Descripcion,
    string Valor,
    string TipoDato,
    string? Grupo,
    bool Editable);
