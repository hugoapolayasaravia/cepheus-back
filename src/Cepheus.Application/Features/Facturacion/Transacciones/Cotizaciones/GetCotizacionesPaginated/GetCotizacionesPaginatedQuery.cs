using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.GetCotizacionesPaginated
{
    public class GetCotizacionesPaginatedQuery : PagedRequest, IRequest<PagedResult<CotizacionResponse>>
    {
        public string? NegocioCode { get; set; }
        public string? Year { get; set; }
        public string? VendedorCode { get; set; }
        public string? ClienteCode { get; set; }
        public string? Status { get; set; }
        public string? Search { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        /// <summary>
        /// Restringe el listado a las cotizaciones del ejecutivo vinculado a este usuario (Vendedor.UserId).
        /// Solo lo fija el endpoint (setter privado: no se enlaza desde la URL) cuando el usuario no tiene
        /// el permiso COTIZACIONESVENTA.VIEW_ALL (en el legacy eran 3 usuarios fijos).
        /// </summary>
        public int? OnlyUserId { get; private set; }

        public void RestrictToUser(int userId) => OnlyUserId = userId;
    }
}
