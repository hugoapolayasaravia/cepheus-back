using Cepheus.API.Endpoints.Contabilidad.Reportes;

namespace Cepheus.API.Extensions.Endpoints.Contabilidad;

public static class ContabilidadReportesEndpointsExtensions
{
    public static WebApplication MapContabilidadReportesEndpoints(this WebApplication app)
    {
        app.MapReportesContabilidadEndpoints();

        return app;
    }
}
