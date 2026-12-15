using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.CargarDatosDetraccionVenta
{
    /// <summary>
    /// Vuelve a cargar las facturas del rango y series del lote Pendiente, reemplazando las líneas
    /// (legacy ue_cargadatos / ue_creadetalle: borra DDetraccion y la crea de nuevo).
    /// </summary>
    public record CargarDatosDetraccionVentaCommand(string Year, string LotNumber) : IRequest<DetraccionVentaResponse>;
}
