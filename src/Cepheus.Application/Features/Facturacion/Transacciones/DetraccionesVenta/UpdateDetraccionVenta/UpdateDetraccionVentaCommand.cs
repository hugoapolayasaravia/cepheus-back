using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.UpdateDetraccionVenta
{
    /// <summary>
    /// Modifica la cabecera de un lote Pendiente (rango de fechas y series; legacy ue_set_btn_mod_dw). No cambia las
    /// líneas: para volver a seleccionar las facturas se usa Cargar datos.
    /// </summary>
    public record UpdateDetraccionVentaCommand(
        string Year,
        string LotNumber,
        DateTime StartDate,
        DateTime EndDate,
        string? Series1,
        string? Series2
    ) : IRequest<DetraccionVentaResponse>;
}
