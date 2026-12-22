using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Contabilidad.Enum;
using Microsoft.EntityFrameworkCore;
using Cepheus.Domain.Contabilidad.Transacciones;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.Common
{
    /// <summary>Mismas reglas de edición que el Update de cabecera: solo Pendiente, sin pagos y sin asiento.</summary>
    public static class DocumentoCompraEdicionRules
    {
        public static void EnsureEditable(DocumentoCompra doc, string accion)
        {
            if (doc.Estado != EstadoDocumentoCompra.Pendiente)
            {
                throw new InvalidOperationException(
                    $"El documento está en estado '{doc.Estado}' y ya no admite {accion}.");
            }

            if (doc.PagadoSol > 0)
            {
                throw new InvalidOperationException(
                    $"El documento ya tiene pagos registrados y no admite {accion}.");
            }

            if (!string.IsNullOrWhiteSpace(doc.AsientoProvisionCode))
            {
                throw new InvalidOperationException(
                    $"El documento ya generó el asiento de provisión {doc.AsientoProvisionCode} y no admite {accion}.");
            }
        }

        /// <summary>
        /// Legacy: el menú de líneas solo existe cuando el documento no viene de una orden (codigo_com vacío).
        /// Las líneas de un documento ligado a una orden se generan desde la orden.
        /// </summary>
        public static void EnsureSinOrden(DocumentoCompra doc, string accion)
        {
            if (!string.IsNullOrWhiteSpace(doc.OrdenCode))
            {
                throw new InvalidOperationException(
                    $"El documento está ligado a la orden {doc.OrdenCode} y no admite {accion} manualmente.");
            }
        }

        /// <summary>
        /// Legacy (w_com_reg_documentos, Modificar): un documento incluido en una detracción no se modifica.
        /// </summary>
        public static async Task EnsureNotInDetraccionAsync(
            IUnitOfWork uow, DocumentoCompra doc, string accion, CancellationToken cancellationToken)
        {
            var enDetraccion = await uow.Contabilidad.Transacciones.DetraccionDocumentos.Query()
                .AnyAsync(x => x.ComprobantePagoCode == doc.ComprobantePagoCode
                               && x.ProveedorCode == doc.ProveedorCode
                               && x.NumeroDocumento == doc.NumeroDocumento, cancellationToken);
            if (enDetraccion)
            {
                throw new InvalidOperationException(
                    $"El documento está incluido en una detracción y no admite {accion}.");
            }
        }
    }
}
