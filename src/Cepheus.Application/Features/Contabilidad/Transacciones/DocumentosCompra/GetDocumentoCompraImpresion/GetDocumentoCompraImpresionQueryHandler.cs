using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.GetDocumentoCompraImpresion
{
    public class GetDocumentoCompraImpresionQueryHandler
        : IRequestHandler<GetDocumentoCompraImpresionQuery, DocumentoCompraImpresionResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetDocumentoCompraImpresionQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DocumentoCompraImpresionResponse> Handle(
            GetDocumentoCompraImpresionQuery request, CancellationToken cancellationToken)
        {
            var tdo = request.ComprobantePagoCode.Trim().ToUpperInvariant();
            var prv = request.ProveedorCode.Trim().ToUpperInvariant();
            var numero = request.NumeroDocumento.Trim();

            var d = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .AsNoTracking()
                .Include(x => x.Detalles).ThenInclude(l => l.CuentaContable)
                .Include(x => x.Proveedor)
                .Include(x => x.ComprobantePago)
                .Include(x => x.FormaPago)
                .Include(x => x.Moneda)
                .FirstOrDefaultAsync(x => x.ComprobantePagoCode == tdo && x.ProveedorCode == prv && x.NumeroDocumento == numero,
                    cancellationToken)
                ?? throw new KeyNotFoundException($"Documento {tdo} {numero} del proveedor {prv} no encontrado.");

            var tc = await DocumentoCompraTipoCambioResolver.GetVentaAsync(
                _uow, d.MonedaCode, d.TipoCambioFecha, cancellationToken);

            return new DocumentoCompraImpresionResponse
            {
                ComprobantePagoCode = d.ComprobantePagoCode,
                ComprobantePagoName = d.ComprobantePago.Name,
                NumeroDocumento = d.NumeroDocumento,
                ProveedorCode = d.ProveedorCode,
                ProveedorName = d.Proveedor.LegalName,
                ProveedorDocumento = d.Proveedor.DocumentNumber,
                FechaEmision = d.FechaEmision,
                FechaRecepcion = d.FechaRecepcion,
                FechaVencimiento = d.FechaVencimiento,
                FormaPagoName = d.FormaPago.Name,
                MonedaCode = d.MonedaCode,
                MonedaSimbolo = d.Moneda.Symbol,
                TipoCambioVenta = tc,
                Glosa = d.Glosa,
                Estado = d.Estado.ToString(),
                AsientoProvisionCode = d.AsientoProvisionCode,
                OrdenCode = d.OrdenCode,
                Procedencia = d.Procedencia?.ToString(),
                DocumentoOrigen = string.IsNullOrWhiteSpace(d.DocumentoOrigenNumero)
                    ? null
                    : $"{d.DocumentoOrigenComprobantePagoCode} {d.DocumentoOrigenNumero}",
                AfectaIgv = d.ComprobantePago.AffectsIgv,
                AfectaRenta = d.ComprobantePago.AffectsIncomeTax,
                AfectaFonavi = d.ComprobantePago.AffectsFonavi,
                EsNoGravable = d.ComprobantePago.IsNonTaxable,
                EsServicio = d.ComprobantePago.IsService,
                AfectaIgvExterior = d.ComprobantePago.AffectsForeignIgv,
                ParcialSol = d.ParcialSol,
                IgvSol = d.IgvSol,
                NoGravableSol = d.NoGravableSol,
                RentaSol = d.RentaSol,
                FonaviSol = d.FonaviSol,
                ServicioSol = d.ServicioSol,
                IgvExteriorSol = d.IgvExteriorSol,
                TotalSol = d.TotalSol,
                CreatedBy = d.CreatedBy,
                CreatedAt = d.CreatedAt,
                Detalles = d.Detalles.OrderBy(l => l.ItemNumber).Select(l => new DocumentoCompraImpresionLinea
                {
                    ItemNumber = l.ItemNumber,
                    PlantaCode = l.PlantaCode,
                    CuentaContableCode = l.CuentaContableCode,
                    CuentaContableName = l.CuentaContable.Name,
                    AnexoCode = l.AnexoCode,
                    Detalle = l.Detalle,
                    UnidadMedidaCode = l.UnidadMedidaCode,
                    Cantidad = l.Cantidad,
                    PrecioSol = l.PrecioSol,
                    ParcialSol = l.ParcialSol
                }).ToList()
            };
        }
    }
}
