using Cepheus.Application.Features.Rrhh.Transacciones.ProvisionBeneficios;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Transacciones
{
    public static class ProvisionBeneficiosEndpoints
    {
        public static void MapProvisionBeneficiosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/transacciones/provision-beneficios")
                .WithTags("Provisión de beneficios sociales (RRHH)")
                .RequireAuthorization();

            group.MapGet("/listado", async ([AsParameters] ListadoProvisionQuery query, ISender sender) =>
                Results.Ok(await sender.Send(query)))
            .WithName("ListadoProvisionBeneficios")
            .RequireAuthorization("PROVISIONBENEFICIOS.VIEW");

            group.MapPost("/procesar", async (ProcesarProvisionCommand command, ISender sender) =>
                Results.Ok(await sender.Send(command)))
            .WithName("ProcesarProvisionBeneficios")
            .RequireAuthorization("PROVISIONBENEFICIOS.UPDATE");

            group.MapGet("/asiento", async (int year, string month, string tipoTrabajadorCode, ISender sender) =>
                Results.Ok(await sender.Send(new GetAsientoProvisionQuery(year, month, tipoTrabajadorCode))))
            .WithName("GetAsientoProvision")
            .RequireAuthorization("PROVISIONBENEFICIOS.VIEW");

            group.MapPost("/asiento", async (GenerarAsientoProvisionCommand command, ISender sender) =>
                Results.Ok(await sender.Send(command)))
            .WithName("GenerarAsientoProvision")
            .RequireAuthorization("PROVISIONBENEFICIOS.UPDATE");

            group.MapPost("/asiento/anular", async (AnularAsientoProvisionCommand command, ISender sender) =>
            {
                await sender.Send(command);
                return Results.NoContent();
            })
            .WithName("AnularAsientoProvision")
            .RequireAuthorization("PROVISIONBENEFICIOS.UPDATE");
        }
    }
}
