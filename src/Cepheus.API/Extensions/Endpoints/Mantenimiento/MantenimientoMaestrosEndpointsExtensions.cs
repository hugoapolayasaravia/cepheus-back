using Cepheus.API.Endpoints.Mantenimiento.Catalogos;
using Cepheus.API.Endpoints.Mantenimiento.Maestros;
using Cepheus.API.Endpoints.Mantenimiento.Transacciones;

namespace Cepheus.API.Extensions.Endpoints.Mantenimiento;

public static class MantenimientoMaestrosEndpointsExtensions
{
    public static WebApplication MapMantenimientoMaestrosEndpoints(
        this WebApplication app)
    {
        app.MapEquiposEndpoints();
        app.MapMaquinasPlantaEndpoints();
        app.MapCentrosEjecutoresEndpoints();
        app.MapSubCentrosEjecutoresEndpoints();
        app.MapVerbosActividadEndpoints();
        app.MapObjetosActividadEndpoints();
        app.MapActividadesEndpoints();
        app.MapPlanesPreventivoEndpoints();
        app.MapActividadesMantenimientoEndpoints();

        return app;
    }
}