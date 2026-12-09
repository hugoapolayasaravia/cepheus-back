using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Formulas.GetFormulas;

/// <summary>Conceptos calculables de la planificación con sus opciones de fórmula y cuál está activa.</summary>
public sealed record GetFormulasQuery : IRequest<IReadOnlyList<FormulaConceptoResponse>>;

public sealed record FormulaConceptoResponse(
    string Code,
    string Name,
    string? FormulaActiva,
    bool IsActive,
    IReadOnlyList<FormulaOpcionResponse> Opciones);

public sealed record FormulaOpcionResponse(
    string Code,
    string Descripcion,
    string Formula,
    bool IsActive,
    bool RequiereParametros,
    string? DescripcionParametros,
    IReadOnlyList<FormulaParametroResponse> Parametros);

public sealed record FormulaParametroResponse(
    string Code,
    string Descripcion,
    string? ValorDefault,
    string TipoDato,
    bool Obligatorio,
    string? Origen);
