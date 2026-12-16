using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Dashboard;

/// <summary>
/// Dashboard gerencial (solo lectura). Los tres tableros usan la misma forma de respuesta: indicadores (KPI), gráficos y
/// tablas; así la pantalla y el Excel se arman con un solo código. Montos en la moneda pedida (PEN o USD).
/// </summary>
public sealed record DashKpi(
    string Clave, string Titulo, decimal Valor, decimal? Anterior, decimal? AnioAnterior,
    string Formato, bool MenorEsMejor, string? Nota = null);

public sealed record DashSerie(string Nombre, IReadOnlyList<decimal> Valores);

/// <summary>Tipo: "barras" | "apiladas" | "linea". Formato del eje: money | int | pct | days | hours.</summary>
public sealed record DashGrafico(
    string Clave, string Titulo, string Tipo, IReadOnlyList<string> Etiquetas, IReadOnlyList<DashSerie> Series, string Formato);

/// <summary>Formatos de columna: text | money | int | pct | days | hours | date.</summary>
public sealed record DashTabla(
    string Clave, string Titulo, IReadOnlyList<string> Columnas, IReadOnlyList<string> Formatos, IReadOnlyList<object?[]> Filas);

public sealed record DashboardResponse(
    string Tablero, string Titulo, string Periodo, string Moneda, IReadOnlyList<string> Plantas,
    IReadOnlyList<DashKpi> Kpis, IReadOnlyList<DashGrafico> Graficos, IReadOnlyList<DashTabla> Tablas,
    IReadOnlyList<string> Notas);

/// <param name="Tablero">portada | abastecimiento | mantenimiento</param>
/// <param name="Periodo">Mes en formato yyyy-MM (vacío = mes actual).</param>
/// <param name="PlantaCode">Vacío o "T" = todos los almacenes del usuario.</param>
/// <param name="Moneda">PEN (por defecto) o USD.</param>
public sealed record GetDashboardQuery(string Tablero, string? Periodo, string? PlantaCode, string? Moneda)
    : IRequest<DashboardResponse>;

public sealed record ExportDashboardQuery(string Tablero, string? Periodo, string? PlantaCode, string? Moneda)
    : IRequest<ExportFileResponse>;
