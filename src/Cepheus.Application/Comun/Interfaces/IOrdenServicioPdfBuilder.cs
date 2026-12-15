using Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.Common;

namespace Cepheus.Application.Comun.Interfaces
{
    /// <summary>Arma el PDF de una orden de servicio (el que se adjunta al correo del proveedor). La implementación vive en Infrastructure.</summary>
    public interface IOrdenServicioPdfBuilder
    {
        byte[] Build(OrdenServicioImpresion orden);
    }
}
