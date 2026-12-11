using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.Common;

namespace Cepheus.Application.Comun.Interfaces
{
    /// <summary>Arma el PDF de una orden de compra (el mismo formato de «Imprimir»). La implementación vive en Infrastructure.</summary>
    public interface IOrdenCompraPdfBuilder
    {
        byte[] Build(OrdenCompraImpresion orden);
    }
}
