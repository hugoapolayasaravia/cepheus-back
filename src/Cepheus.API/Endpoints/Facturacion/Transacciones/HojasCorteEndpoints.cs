using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.AnularHojaCorte;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.CopiarHojaCorte;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.CreateHojaCorte;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.EnviarCorreoHojaCorte;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.GetHojaCorteByCode;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.GetHojasCortePaginated;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.GuardarHojaCorte;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.HojaCorteDetalles.CreateHojaCorteDetalle;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.HojaCorteDetalles.DeleteHojaCorteDetalle;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.HojaCorteDetalles.UpdateHojaCorteDetalle;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.ReporteHojaCorte;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.UpdateHojaCorte;
using Cepheus.Application.Comun.Interfaces;
using MediatR;

namespace Cepheus.API.Endpoints.Facturacion.Transacciones;

public static class HojasCorteEndpoints
{
    public static void MapHojasCorteEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/facturacion/transacciones/hojas-corte")
            .WithTags("Hojas de Corte (Facturación)")
            .RequireAuthorization();

        group.MapPost("/", async (CreateHojaCorteCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);

            return Results.Created(
                $"/api/facturacion/transacciones/hojas-corte/{result.Year}/{result.Code}",
                result);
        })
        .WithName("CreateHojaCorte")
        .RequireAuthorization("HOJASCORTE.CREATE");

        // Búsqueda: parámetros literales de ges_sp_bus_hoja_corte.
        group.MapGet("/paged", async ([AsParameters] GetHojasCortePaginatedQuery query, ISender sender) =>
            Results.Ok(await sender.Send(query)))
        .WithName("GetHojasCortePagedQueryString")
        .RequireAuthorization("HOJASCORTE.VIEW");

        group.MapPost("/paged/body", async (GetHojasCortePaginatedQuery query, ISender sender) =>
            Results.Ok(await sender.Send(query)))
        .WithName("GetHojasCortePagedBody")
        .RequireAuthorization("HOJASCORTE.VIEW");

        // Reporte de Hoja de Corte: parámetros literales de ges_sp_rpt_hoja_corte (sin paginar; una fila por línea de detalle).
        group.MapGet("/reporte", async ([AsParameters] ReporteHojaCorteQuery query, ISender sender) =>
            Results.Ok(await sender.Send(query)))
        .WithName("ReporteHojaCorte")
        .RequireAuthorization("HOJASCORTE.VIEW");

        // Nombre de la empresa para el encabezado del reporte impreso (appsettings: Reports:CompanyName).
        group.MapGet("/empresa", (IReportSettings settings) => Results.Ok(new { companyName = settings.CompanyName }))
        .WithName("EmpresaHojaCorte")
        .RequireAuthorization("HOJASCORTE.VIEW");

        group.MapGet("/{year}/{code}", async (string year, string code, ISender sender) =>
            Results.Ok(await sender.Send(new GetHojaCorteByCodeQuery(year, code))))
        .WithName("GetHojaCorteByCode")
        .RequireAuthorization("HOJASCORTE.VIEW");

        group.MapPut("/{year}/{code}", async (
            string year,
            string code,
            UpdateHojaCorteRequest body,
            ISender sender) =>
            Results.Ok(await sender.Send(new UpdateHojaCorteCommand(year, code, body))))
        .WithName("UpdateHojaCorte")
        .RequireAuthorization("HOJASCORTE.UPDATE");

        // Importar desde Excel (.xlsx): solo LEE el archivo y devuelve las filas; no graba nada (graba la pantalla).
        group.MapPost("/importar-excel", (IFormFile file) =>
        {
            if (file is null || file.Length == 0)
            {
                throw new InvalidOperationException("El archivo está vacío.");
            }

            if (!string.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Solo se admiten archivos .xlsx. Si su plantilla es .xls, ábrala en Excel y use Guardar como > Libro de Excel (.xlsx).");
            }

            try
            {
                using var stream = file.OpenReadStream();
                return Results.Ok(HojaCorteExcelReader.Leer(stream));
            }
            catch (Exception ex) when (ex is not InvalidOperationException)
            {
                throw new InvalidOperationException("No se pudo leer el archivo de Excel: " + ex.Message, ex);
            }
        })
        .DisableAntiforgery()
        .WithName("ImportarExcelHojaCorte")
        .RequireAuthorization("HOJASCORTE.VIEW");

        // Guardado completo (cabecera + todas las líneas) en una sola operación: es el que usa la pantalla.
        group.MapPut("/{year}/{code}/completo", async (
            string year,
            string code,
            GuardarHojaCorteRequest body,
            ISender sender) =>
            Results.Ok(await sender.Send(new GuardarHojaCorteCommand(year, code, body))))
        .WithName("GuardarHojaCorte")
        .RequireAuthorization("HOJASCORTE.UPDATE");

        // Copiar: la copia nace Pendiente con la hoja de origen en ParentYear/ParentCode.
        group.MapPost("/{year}/{code}/copiar", async (string year, string code, ISender sender) =>
        {
            var result = await sender.Send(new CopiarHojaCorteCommand(year, code));

            return Results.Created(
                $"/api/facturacion/transacciones/hojas-corte/{result.Year}/{result.Code}",
                result);
        })
        .WithName("CopiarHojaCorte")
        .RequireAuthorization("HOJASCORTE.CREATE");

        // Correo: envía la hoja de corte (Pendiente) con su PDF adjunto. Permiso de consulta, como imprimir.
        group.MapPost("/{year}/{code}/correo", async (
            string year,
            string code,
            EnviarCorreoHojaCorteRequest body,
            ISender sender) =>
            Results.Ok(await sender.Send(new EnviarCorreoHojaCorteCommand(year, code, body))))
        .WithName("EnviarCorreoHojaCorte")
        .RequireAuthorization("HOJASCORTE.VIEW");

        // Anulación: mismo permiso UPDATE que el resto de transacciones.
        group.MapDelete("/{year}/{code}", async (string year, string code, ISender sender) =>
            Results.Ok(await sender.Send(new AnularHojaCorteCommand(year, code))))
        .WithName("AnularHojaCorte")
        .RequireAuthorization("HOJASCORTE.UPDATE");

        // ---------------------------------------------------------------- líneas

        group.MapPost("/{year}/{code}/detalles", async (
            string year,
            string code,
            HojaCorteDetalleRequest body,
            ISender sender) =>
            Results.Ok(await sender.Send(new CreateHojaCorteDetalleCommand(year, code, body))))
        .WithName("CreateHojaCorteDetalle")
        .RequireAuthorization("HOJASCORTE.UPDATE");

        group.MapPut("/{year}/{code}/detalles/{productoTipoCode}/{productoCode}/{itemNumber:int}", async (
            string year,
            string code,
            string productoTipoCode,
            string productoCode,
            int itemNumber,
            UpdateHojaCorteDetalleRequest body,
            ISender sender) =>
            Results.Ok(await sender.Send(new UpdateHojaCorteDetalleCommand(
                year, code, productoTipoCode, productoCode, itemNumber, body))))
        .WithName("UpdateHojaCorteDetalle")
        .RequireAuthorization("HOJASCORTE.UPDATE");

        group.MapDelete("/{year}/{code}/detalles/{productoTipoCode}/{productoCode}/{itemNumber:int}", async (
            string year,
            string code,
            string productoTipoCode,
            string productoCode,
            int itemNumber,
            ISender sender) =>
            Results.Ok(await sender.Send(new DeleteHojaCorteDetalleCommand(
                year, code, productoTipoCode, productoCode, itemNumber))))
        .WithName("DeleteHojaCorteDetalle")
        .RequireAuthorization("HOJASCORTE.UPDATE");
    }
}
