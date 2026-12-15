using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.Common
{
    internal static class TransporteRespuesta
    {
        /// <summary>Recarga el documento sin seguimiento y arma la misma respuesta que GetDocumentoCompraByKey.</summary>
        public static async Task<DocumentoCompraResponse> CargarAsync(
            IUnitOfWork uow, string tdo, string prv, string numero, CancellationToken cancellationToken)
        {
            var doc = await uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .AsNoTracking()
                .Include(d => d.Proveedor)
                .Include(d => d.Detalles)
                .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tdo && d.ProveedorCode == prv && d.NumeroDocumento == numero,
                    cancellationToken)
                ?? throw new KeyNotFoundException($"Documento {tdo} {numero} del proveedor {prv} no encontrado.");

            var response = DocumentoCompraMapper.Map(doc);
            response.PendienteSol = doc.PendienteSol;
            response.TipoCambioVenta = await DocumentoCompraTipoCambioResolver.GetVentaAsync(
                uow, doc.MonedaCode, doc.TipoCambioFecha, cancellationToken);
            return response;
        }
    }
}
