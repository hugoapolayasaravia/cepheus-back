using Cepheus.Domain.Contabilidad.Transacciones;

namespace Cepheus.Application.Comun.Interfaces.UnitOfWork
{
    public interface IContabilidadTransaccionesUnitOfWork
    {
        IRepository<DocumentoCompra> DocumentosCompra { get; }
        IRepository<DocumentoCompraDetalle> DocumentoCompraDetalles { get; }
        IRepository<DocumentoCompraGuiaTransporte> DocumentoCompraGuiasTransporte { get; }
        IRepository<AsientoContable> AsientosContables { get; }
        IRepository<AsientoContableDetalle> AsientoContableDetalles { get; }

        IRepository<CajaChica> CajasChica { get; }
        IRepository<CajaChicaDetalle> CajasChicaDetalle { get; }

        IRepository<Detraccion> Detracciones { get; }
        IRepository<DetraccionItem> DetraccionItems { get; }
        IRepository<DetraccionDocumento> DetraccionDocumentos { get; }

        IRepository<PagoProveedor> PagosProveedor { get; }
        IRepository<PagoProveedorDetalle> PagoProveedorDetalles { get; }
        IRepository<ChequeVario> ChequesVarios { get; }
        IRepository<ChequeVarioLinea> ChequeVarioLineas { get; }
    }
}