using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common
{
    public static class ChequeMixtoMapper
    {
        public static async Task<ChequeMixtoResponse?> LoadAsync(
            IUnitOfWork uow, string code, CancellationToken cancellationToken)
        {
            var cheque = await PagoProveedorMapper.LoadAsync(uow, code, cancellationToken);
            if (cheque is null || (cheque.Tipo != TipoPagoProveedor.Mixtos && cheque.Tipo != TipoPagoProveedor.Clientes))
            {
                return null;
            }

            var filas = await uow.Facturacion.Transacciones.ChequesMixtosDocumentos.Query()
                .AsNoTracking()
                .Where(r => r.ChequeCode == code && r.ChequeType == ChequeMixtoRules.TipoVenta)
                .OrderBy(r => r.TypeCode).ThenBy(r => r.DocumentNumber)
                .ToListAsync(cancellationToken);

            return new ChequeMixtoResponse
            {
                Cheque = cheque,
                DocumentosVenta = filas.Select(r => new ChequeMixtoVentaResponse
                {
                    ComprobantePagoCode = r.TypeCode.Trim(),
                    NumeroDocumento = r.DocumentNumber.Trim(),
                    FechaEmision = r.DocumentDate,
                    TotalSol = r.DocumentTotalSoles,
                    PendienteSol = r.DocumentPendingSoles,
                    PagoSol = r.PaidSoles,
                    PagoRealSol = r.RealPaidSoles,
                    DiferenciaSol = r.DifferenceSoles,
                    AsientoProvisionCode = r.ProvisionEntryNumber
                }).ToList()
            };
        }
    }
}
