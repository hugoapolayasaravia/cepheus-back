using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GetDetraccionesVentaPaginated
{
    /// <summary>
    /// Búsqueda de lotes (legacy w_bus_detraccion / FA_BuscaDetraccion: año, lote y estado). Se agrega la fecha
    /// de proceso. Estado: Pendiente, Procesado o Anulado. No trae las facturas.
    /// </summary>
    public class GetDetraccionesVentaPaginatedQuery : PagedRequest, IRequest<PagedResult<DetraccionVentaResponse>>
    {
        public string? Year { get; set; }
        public string? LotNumber { get; set; }
        public DateTime? ProcessDate { get; set; }
        public string? Status { get; set; }
    }
}
