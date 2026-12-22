using Cepheus.API.Endpoints.Rrhh.Transacciones;

namespace Cepheus.API.Extensions.Endpoints.Rrhh;

public static class RrhhTransaccionesEndpointsExtensions
{
    public static WebApplication MapRrhhTransaccionesEndpoints(
        this WebApplication app)
    {
        app.MapHorariosSemanaEndpoints();

        return app;
    }
}
