using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.GetOrdenPendienteDocumentoCompra
{
    /// <summary>Procedencia: OrdenCompra | OrdenServicio. Devuelve la orden y sus líneas con saldo pendiente de facturar.</summary>
    public record GetOrdenPendienteDocumentoCompraQuery(string Procedencia, string PlantaCode, string Code, DateOnly? Fecha = null)
        : IRequest<OrdenPendienteResponse>;
}
