using Cepheus.Application.Features.Facturacion.Transacciones.GuiasTiempos;
using Cepheus.Application.Features.Facturacion.Transacciones.OrdenesTrabajoVenta.GenerarOrdenTrabajoSaldo;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesBomba;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesOtros.CartaDespachoOtros;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesSoporte;
using Cepheus.Application.Features.Facturacion.Transacciones.TiemposBomba;
using MediatR;

namespace Cepheus.API.Endpoints.Facturacion.Transacciones;

/// <summary>
/// Apoyo de la programación de órdenes de trabajo: catálogos (frecuencia, coordinador, cuadrante, turno, bombas),
/// tiempos de las guías, tiempos de bomba de una programación y programación de bombas.
/// </summary>
public static class ProgramacionesApoyoEndpoints
{
    private const string Base = "/api/facturacion/transacciones";

    public static void MapProgramacionesApoyoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Base)
            .WithTags("Programación de OT - apoyo (Facturación)")
            .RequireAuthorization();

        // ---- Catálogos para combos / ayudas
        group.MapGet("/programaciones-soporte", async (ISender sender) =>
            Results.Ok(await sender.Send(new GetProgramacionSoporteQuery())))
        .WithName("GetProgramacionSoporte");

        // ---- O.T. Saldo (genera una OT de tipo Saldo desde la programación)
        group.MapGet("/programaciones-concreto/{code}/ot-saldo", async (string code, ISender sender) =>
            Results.Ok(await sender.Send(new GetOrdenTrabajoSaldoInfoQuery { ProgramacionCode = code })))
        .WithName("GetOrdenTrabajoSaldoInfo")
        .RequireAuthorization("PROGRAMACIONCONCRETO.SALDO");

        group.MapPost("/programaciones-concreto/{code}/ot-saldo", async (string code, List<SaldoLineaRequest> lineas, ISender sender) =>
            Results.Ok(await sender.Send(new GenerarOrdenTrabajoSaldoCommand { ProgramacionCode = code, Lineas = lineas })))
        .WithName("GenerarOrdenTrabajoSaldo")
        .RequireAuthorization("PROGRAMACIONCONCRETO.SALDO");

        // ---- Programación de Otros: carta de despacho y correlativo de ladrillera
        group.MapGet("/programaciones-otros/{code}/carta-despacho", async (string code, ISender sender) =>
            Results.Ok(await sender.Send(new GetCartaDespachoOtrosQuery { Code = code })))
        .WithName("GetCartaDespachoOtros")
        .RequireAuthorization("PROGRAMACIONESOTROS.VIEW");

        group.MapGet("/programaciones-otros/{code}/correlativo-ladrillera", async (string code, ISender sender) =>
            Results.Ok(await sender.Send(new GetSiguienteCorrelativoLadrilleraQuery { Code = code })))
        .WithName("GetSiguienteCorrelativoLadrillera")
        .RequireAuthorization("PROGRAMACIONESOTROS.LADRILLERA");

        group.MapPost("/programaciones-otros/{code}/correlativo-ladrillera", async (string code, ISender sender) =>
            Results.Ok(await sender.Send(new AsignarCorrelativoLadrilleraCommand { Code = code })))
        .WithName("AsignarCorrelativoLadrillera")
        .RequireAuthorization("PROGRAMACIONESOTROS.LADRILLERA");

        // ---- Tiempos de guía
        group.MapGet("/guias-tiempos/paged", async ([AsParameters] GetGuiasTiemposPaginatedQuery query, ISender sender) =>
            Results.Ok(await sender.Send(query)))
        .WithName("GetGuiasTiemposPaginated")
        .RequireAuthorization("TIEMPOSGUIAS.VIEW");

        group.MapGet("/guias-tiempos/{number}", async (string number, ISender sender) =>
            Results.Ok(await sender.Send(new GetGuiaTiemposQuery { Number = number })))
        .WithName("GetGuiaTiempos")
        .RequireAuthorization("TIEMPOSGUIAS.VIEW");

        group.MapPut("/guias-tiempos/{number}", async (string number, GuiaTiemposFields body, ISender sender) =>
            Results.Ok(await sender.Send(new SaveGuiaTiemposCommand { Number = number, Data = body })))
        .WithName("SaveGuiaTiempos")
        .RequireAuthorization("TIEMPOSGUIAS.UPDATE");

        // ---- Tiempos de bomba de una programación de concreto
        group.MapGet("/programaciones-concreto/{code}/tiempos-bomba", async (string code, ISender sender) =>
            Results.Ok(await sender.Send(new GetTiemposBombaQuery { Code = code })))
        .WithName("GetTiemposBomba")
        .RequireAuthorization("TIEMPOSGUIAS.VIEW");

        group.MapPut("/programaciones-concreto/{code}/tiempos-bomba", async (string code, TiemposBombaFields body, ISender sender) =>
            Results.Ok(await sender.Send(new SaveTiemposBombaCommand { Code = code, Data = body })))
        .WithName("SaveTiemposBomba")
        .RequireAuthorization("TIEMPOSGUIAS.UPDATE");

        // ---- Programación de bombas
        var bombas = app.MapGroup(Base + "/programaciones-bomba")
            .WithTags("Programaciones de Bomba (Facturación)")
            .RequireAuthorization();

        bombas.MapPost("/", async (CreateProgramacionBombaCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return Results.Created($"{Base}/programaciones-bomba/{result.Code}", result);
        })
        .WithName("CreateProgramacionBomba")
        .RequireAuthorization("PROGRAMACIONESBOMBA.CREATE");

        bombas.MapGet("/paged", async ([AsParameters] GetProgramacionesBombaPaginatedQuery query, ISender sender) =>
            Results.Ok(await sender.Send(query)))
        .WithName("GetProgramacionesBombaPaginated")
        .RequireAuthorization("PROGRAMACIONESBOMBA.VIEW");

        bombas.MapGet("/{code}", async (string code, ISender sender) =>
            Results.Ok(await sender.Send(new GetProgramacionBombaByCodeQuery { Code = code })))
        .WithName("GetProgramacionBombaByCode")
        .RequireAuthorization("PROGRAMACIONESBOMBA.VIEW");

        bombas.MapPut("/{code}", async (string code, ProgramacionBombaFields body, ISender sender) =>
            Results.Ok(await sender.Send(new UpdateProgramacionBombaCommand { Code = code, Data = body })))
        .WithName("UpdateProgramacionBomba")
        .RequireAuthorization("PROGRAMACIONESBOMBA.UPDATE");

        bombas.MapDelete("/{code}", async (string code, ISender sender) =>
            Results.Ok(await sender.Send(new AnularProgramacionBombaCommand { Code = code })))
        .WithName("AnularProgramacionBomba")
        .RequireAuthorization("PROGRAMACIONESBOMBA.ANNUL");
    }
}
