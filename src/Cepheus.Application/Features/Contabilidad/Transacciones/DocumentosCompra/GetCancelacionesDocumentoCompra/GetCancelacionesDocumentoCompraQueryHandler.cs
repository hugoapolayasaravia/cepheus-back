using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.GetCancelacionesDocumentoCompra
{
    public class GetCancelacionesDocumentoCompraQueryHandler
        : IRequestHandler<GetCancelacionesDocumentoCompraQuery, List<CancelacionDocumentoCompraResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetCancelacionesDocumentoCompraQueryHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<List<CancelacionDocumentoCompraResponse>> Handle(
            GetCancelacionesDocumentoCompraQuery r, CancellationToken ct)
        {
            var tipo = r.ComprobantePagoCode.Trim().ToUpperInvariant();
            var prv = r.ProveedorCode.Trim();
            var num = r.NumeroDocumento.Trim();

            var pagos = await _uow.Contabilidad.Transacciones.PagosProveedor.Query()
                .AsNoTracking()
                .Where(p => p.Detalles.Any(d => d.ComprobantePagoCode == tipo && d.ProveedorCode == prv && d.NumeroDocumento == num))
                .OrderBy(p => p.FechaEmision).ThenBy(p => p.Code)
                .Select(p => new
                {
                    p,
                    banco = p.Banco.Name,
                    d = p.Detalles.First(x => x.ComprobantePagoCode == tipo && x.ProveedorCode == prv && x.NumeroDocumento == num)
                })
                .Select(x => new CancelacionDocumentoCompraResponse
                {
                    PagoCode = x.p.Code,
                    FechaEmision = x.p.FechaEmision,
                    NumeroCheque = x.p.NumeroCheque,
                    BancoName = x.banco,
                    MonedaCode = x.p.MonedaCode,
                    TotalSol = x.d.TotalSol,
                    PendienteSol = x.d.PendienteSol,
                    PagoSol = x.d.PagoSol,
                    MontoRetenidoSol = x.d.MontoRetenidoSol,
                    Detraccion = x.d.Detraccion,
                    Estado = x.p.Estado.ToString(),
                    AsientoCancelacionCode = x.p.AsientoCancelacionCode
                })
                .ToListAsync(ct);

            // Legacy co_lst_Doc_Compras_cancelacion: además de los pagos, lista los cheques varios que pagan el documento.
            var varios = await _uow.Contabilidad.Transacciones.ChequesVarios.Query()
                .AsNoTracking()
                .Where(c => c.Lineas.Any(l => l.ComprobantePagoCode == tipo && l.ProveedorCode == prv && l.NumeroDocumento == num))
                .OrderBy(c => c.FechaEmision).ThenBy(c => c.Code)
                .Select(c => new CancelacionDocumentoCompraResponse
                {
                    Origen = "CHEQUEVARIO",
                    PagoCode = c.Code,
                    FechaEmision = c.FechaEmision,
                    NumeroCheque = c.NumeroCheque,
                    BancoName = c.Banco.Name,
                    MonedaCode = c.MonedaCode,
                    TotalSol = 0m,
                    PendienteSol = 0m,
                    PagoSol = c.Lineas
                        .Where(l => l.ComprobantePagoCode == tipo && l.ProveedorCode == prv && l.NumeroDocumento == num)
                        .Sum(l => l.MontoSol),
                    MontoRetenidoSol = 0m,
                    Detraccion = false,
                    Estado = c.Estado.ToString(),
                    AsientoCancelacionCode = c.AsientoCancelacionCode
                })
                .ToListAsync(ct);

            return pagos.Concat(varios).OrderBy(x => x.FechaEmision).ThenBy(x => x.PagoCode).ToList();
        }
    }
}
