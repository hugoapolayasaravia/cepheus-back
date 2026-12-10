using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Articulos.GetArticulosPlani;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Articulos.UpdateArticuloPlani;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Config.GetPlaniConfig;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Config.UpdatePlaniConfig;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.DeleteCorrida;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.EjecutarCorrida;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.ExportSugerencias;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GenerarPedido;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GetCorridas;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GetCorridaSugerencias;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GetDetalleCalculo;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.CopiarFiltros;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.CreateFiltro;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.DeleteFiltro;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.GetFiltros;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Formulas.GetFormulas;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Formulas.SetFormulaActiva;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Periodos.GetPeriodosPendientes;
using MediatR;

namespace Cepheus.API.Endpoints.Logistica.Transacciones;

/// <summary>
/// Planificación de Compras (legacy: tablas pln_* y SP pln_sp_*). Una sola opción, un solo endpoint base.
/// Permisos del programa PLANIFICACOMPRAS: VIEW (consultar), CREATE (ejecutar corrida, crear / copiar filtros),
/// (CREATE también genera el pedido desde las sugerencias), UPDATE (parámetros por artículo, parámetros y fórmulas), DELETE (eliminar corridas y filtros).
/// </summary>
public static class PlanificaComprasEndpoints
{
    public static void MapPlanificaComprasEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/logistica/transacciones/planificacompras")
            .WithTags("Planificación de Compras (Logística)")
            .RequireAuthorization();

        // ------------------------------------------------------------------ corridas
        group.MapPost("/corridas", async (EjecutarCorridaCommand command, ISender sender) =>
            Results.Ok(await sender.Send(command)))
        .WithName("EjecutarCorridaPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.CREATE");

        group.MapGet("/{plantaCode}/corridas", async (string plantaCode, ISender sender) =>
            Results.Ok(await sender.Send(new GetCorridasQuery(plantaCode))))
        .WithName("GetCorridasPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.VIEW");

        group.MapGet("/{plantaCode}/corridas/{periodCode}/{numeroProceso}/sugerencias", async (
            string plantaCode, string periodCode, string numeroProceso,
            bool? soloPendientes, bool? soloConSugerencia, string? articuloCode, ISender sender) =>
            Results.Ok(await sender.Send(new GetCorridaSugerenciasQuery(
                plantaCode, periodCode, numeroProceso,
                soloPendientes ?? true, soloConSugerencia ?? false, articuloCode))))
        .WithName("GetSugerenciasPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.VIEW");

        group.MapGet("/{plantaCode}/corridas/{periodCode}/{numeroProceso}/detalle/{articuloCode}", async (
            string plantaCode, string periodCode, string numeroProceso, string articuloCode, ISender sender) =>
            Results.Ok(await sender.Send(new GetDetalleCalculoQuery(plantaCode, periodCode, numeroProceso, articuloCode))))
        .WithName("GetDetalleCalculoPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.VIEW");

        group.MapDelete("/{plantaCode}/corridas/{periodCode}/{numeroProceso}", async (
            string plantaCode, string periodCode, string numeroProceso, ISender sender) =>
            Results.Ok(await sender.Send(new DeleteCorridaCommand(plantaCode, periodCode, numeroProceso))))
        .WithName("DeleteCorridaPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.DELETE");

        group.MapGet("/{plantaCode}/periodos-pendientes", async (string plantaCode, string? metodo, ISender sender) =>
            Results.Ok(await sender.Send(new GetPeriodosPendientesQuery(plantaCode, metodo))))
        .WithName("GetPeriodosPendientesPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.VIEW");

        group.MapGet("/{plantaCode}/corridas/{periodCode}/{numeroProceso}/export/excel", async (
            string plantaCode, string periodCode, string numeroProceso, bool? soloPendientes, bool? soloConSugerencia, ISender sender) =>
        {
            var file = await sender.Send(new ExportSugerenciasQuery(
                plantaCode, periodCode, numeroProceso, soloPendientes ?? true, soloConSugerencia ?? false));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportSugerenciasPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.EXPORT_EXCEL");

        group.MapPost("/{plantaCode}/corridas/{periodCode}/{numeroProceso}/generar-pedido", async (
            string plantaCode, string periodCode, string numeroProceso, GenerarPedidoRequest body, ISender sender) =>
            Results.Ok(await sender.Send(new GenerarPedidoCommand(
                plantaCode, periodCode, numeroProceso,
                body.TipoPedidoCode, body.TipoValeCode, body.TramiteCode, body.SubCentroCostoCode,
                body.TrabajadorCode, body.UnidadNegocioCode, body.FechaEntrega, body.Observaciones, body.Lineas))))
        .WithName("GenerarPedidoPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.CREATE");

        // ------------------------------------------------------------------ parámetros por artículo
        group.MapGet("/{plantaCode}/articulos", async (
            string plantaCode, string? search, string? metodo, int? pageNumber, int? pageSize, ISender sender) =>
            Results.Ok(await sender.Send(new GetArticulosPlaniQuery
            {
                PlantaCode = plantaCode, Search = search, Metodo = metodo, PageNumber = pageNumber, PageSize = pageSize
            })))
        .WithName("GetArticulosPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.VIEW");

        group.MapPut("/{plantaCode}/articulos/{articuloCode}", async (
            string plantaCode, string articuloCode, UpdateArticuloPlaniRequest body, ISender sender) =>
            Results.Ok(await sender.Send(new UpdateArticuloPlaniCommand(
                plantaCode, articuloCode, body.StockMinimo, body.StockMaximo,
                body.StockSeguridad, body.LoteCompra, body.MultiploCompra))))
        .WithName("UpdateArticuloPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.UPDATE");

        // ------------------------------------------------------------------ filtros
        group.MapGet("/{plantaCode}/filtros", async (string plantaCode, ISender sender) =>
            Results.Ok(await sender.Send(new GetFiltrosQuery(plantaCode))))
        .WithName("GetFiltrosPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.VIEW");

        group.MapPost("/filtros", async (CreateFiltroCommand command, ISender sender) =>
            Results.Ok(await sender.Send(command)))
        .WithName("CreateFiltroPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.CREATE");

        group.MapPost("/filtros/copiar", async (CopiarFiltrosCommand command, ISender sender) =>
            Results.Ok(await sender.Send(command)))
        .WithName("CopiarFiltrosPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.CREATE");

        group.MapDelete("/filtros/{id:int}", async (int id, ISender sender) =>
            Results.Ok(await sender.Send(new DeleteFiltroCommand(id))))
        .WithName("DeleteFiltroPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.DELETE");

        // ------------------------------------------------------------------ parámetros y fórmulas
        group.MapGet("/config", async (ISender sender) =>
            Results.Ok(await sender.Send(new GetPlaniConfigQuery())))
        .WithName("GetConfigPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.VIEW");

        group.MapPut("/config/{code}", async (string code, UpdatePlaniConfigRequest body, ISender sender) =>
            Results.Ok(await sender.Send(new UpdatePlaniConfigCommand(code, body.Valor))))
        .WithName("UpdateConfigPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.UPDATE");

        group.MapGet("/formulas", async (ISender sender) =>
            Results.Ok(await sender.Send(new GetFormulasQuery())))
        .WithName("GetFormulasPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.VIEW");

        group.MapPut("/formulas/{conceptoCode}", async (string conceptoCode, SetFormulaActivaRequest body, ISender sender) =>
            Results.Ok(await sender.Send(new SetFormulaActivaCommand(conceptoCode, body.OpcionCode))))
        .WithName("SetFormulaActivaPlanificacion")
        .RequireAuthorization("PLANIFICACOMPRAS.UPDATE");
    }
}

public sealed record UpdatePlaniConfigRequest(string Valor);

public sealed record GenerarPedidoRequest(
    string TipoPedidoCode,
    string TipoValeCode,
    string TramiteCode,
    string SubCentroCostoCode,
    string TrabajadorCode,
    string UnidadNegocioCode,
    DateTime FechaEntrega,
    string? Observaciones,
    IReadOnlyList<GenerarPedidoLinea> Lineas);

public sealed record UpdateArticuloPlaniRequest(
    decimal StockMinimo,
    decimal StockMaximo,
    decimal StockSeguridad,
    decimal LoteCompra,
    decimal MultiploCompra);

public sealed record SetFormulaActivaRequest(string OpcionCode);
