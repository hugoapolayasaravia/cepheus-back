using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Mantenimiento.Reportes.OrdenesTrabajo;

// ----------------------------------------------------------------- filas

/// <summary>1. Programa diario (legacy Logi_sp_Rpt_OrdenTrabajo_Programa).</summary>
public sealed record ProgramaDiarioFila(
    string PlantaCode, string OtCode, string Actividad, DateTime FechaOt,
    string SubCentroCode, string SubCentroName, DateTime FechaTarea,
    string TrabajadorCode, string TrabajadorName, decimal Tiempo,
    string EquipoCode, string EquipoName, string? Observaciones);

/// <summary>2. Consulta de órdenes de trabajo (legacy Logi_sp_Rpt_OrdenTrabajos).</summary>
public sealed record OtFila(
    string PlantaCode, string OtCode, string Descripcion, string Actividad,
    string EquipoCode, string EquipoName, string SubCentroCode, string SubCentroName,
    string Estado, string ResponsableCode, string ResponsableName, DateTime Fecha);

/// <summary>3. OT valorizadas (legacy Logi_sp_Rpt_MOrdenesTrabajo_Valorizado). Tipo: Mano de obra / Material / Servicio.</summary>
public sealed record OtValorizadoFila(
    string PlantaCode, string OtCode, string Descripcion, DateTime FechaOt, string Estado,
    string EquipoCode, string EquipoName, string ResponsableName,
    string SubCentroCode, string SubCentroName, string TipoOrden, string Turno,
    string Tipo, DateTime Fecha, string Detalle, decimal Cantidad, decimal Unitario, decimal Total);

/// <summary>4, 5 y 6. Tiempo de tarea por trabajador (legacy Logi_sp_Rpt_Ot_Responsables_Tiempo/Tiempos).</summary>
public sealed record TiempoTareaFila(
    string PlantaCode, string OtCode, string TrabajadorCode, string TrabajadorName, DateTime Fecha,
    decimal Tiempo, string Descripcion, string SubCentroCode, string SubCentroName,
    string EquipoCode, string EquipoName);

/// <summary>7. Herramientas pendientes de devolución (legacy Logi_sp_Rpt_Maquina_x_Trabajador_Pendiente).</summary>
public sealed record HerramientaPendienteFila(
    string PlantaCode, string ValeCode, string MaquinaCode, string MaquinaName, DateTime Fecha, string Hora,
    decimal Cantidad, string Estado, string TrabajadorCode, string TrabajadorName, string? OtCode);

/// <summary>8. Horas trabajadas (legacy Logi_sp_Rpt_Ot_TiempoProgramados): centro de costo / sub centro / OT / personal.</summary>
public sealed record HoraTrabajadaFila(
    string PlantaCode, string CentroCostoCode, string CentroCostoName, string SubCentroCode, string SubCentroName,
    string OtCode, string OtDescripcion, DateTime Fecha, string TrabajadorCode, string TrabajadorName,
    string AreaCode, string AreaName, decimal Tiempo, decimal Basico, decimal Costo);

// ----------------------------------------------------------------- consultas

public sealed record GetProgramaDiarioQuery(string? PlantaCode, DateTime Fecha, string? ResponsableCode)
    : IRequest<List<ProgramaDiarioFila>>;

public sealed record GetReporteOtQuery(
    string? PlantaCode, string? Equipo, string? ResponsableCode, string? Estado, string? SubCentroCostoCode,
    DateTime FechaDesde, DateTime FechaHasta, string? PrioridadCode, string? OportunidadCode, string? TipoOrdenCode)
    : IRequest<List<OtFila>>;

public sealed record GetOtValorizadosQuery(
    string? PlantaCode, string? Equipo, string? Estado, DateTime FechaDesde, DateTime FechaHasta)
    : IRequest<List<OtValorizadoFila>>;

public sealed record GetTiempoTareaQuery(
    string? PlantaCode, string? TrabajadorCode, DateTime FechaDesde, DateTime FechaHasta)
    : IRequest<List<TiempoTareaFila>>;

public sealed record GetHerramientasPendientesQuery(string? PlantaCode, string? TrabajadorCode)
    : IRequest<List<HerramientaPendienteFila>>;

public sealed record GetHorasTrabajadasQuery(
    string? PlantaCode, DateTime FechaDesde, DateTime FechaHasta, string? CentroCostoCode,
    string? SubCentroCostoCode, string? TrabajadorCode, string? AreaCode)
    : IRequest<List<HoraTrabajadaFila>>;

/// <summary>
/// Excel de cualquiera de los 8 reportes. Reporte: programa | ot | valorizados | tiempo-trabajo |
/// tiempo-subcentro | tareas-subcentro | herramientas | horas. Vista: "R" resumen / "D" detalle (solo valorizados).
/// </summary>
public sealed record ExportReporteMantenimientoQuery(
    string Reporte, string? Vista, string? PlantaCode, DateTime? Fecha, DateTime? FechaDesde, DateTime? FechaHasta,
    string? ResponsableCode, string? Equipo, string? Estado, string? SubCentroCostoCode, string? PrioridadCode,
    string? OportunidadCode, string? TipoOrdenCode, string? TrabajadorCode, string? CentroCostoCode, string? AreaCode)
    : IRequest<ExportFileResponse>;
