using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.GetDocumentosAsientoMultiple
{
    public class GetDocumentosAsientoMultipleQueryHandler
        : IRequestHandler<GetDocumentosAsientoMultipleQuery, List<DocumentoAsientoMultipleResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetDocumentosAsientoMultipleQueryHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<List<DocumentoAsientoMultipleResponse>> Handle(
            GetDocumentosAsientoMultipleQuery request, CancellationToken cancellationToken)
        {
            var desde = request.Desde.Date;
            var hastaFin = request.Hasta.Date.AddDays(1);
            var prv = string.IsNullOrWhiteSpace(request.ProveedorCode) ? null : request.ProveedorCode.Trim().ToUpperInvariant();

            return await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .AsNoTracking()
                .Where(d => (d.AsientoProvisionCode == null || d.AsientoProvisionCode.Trim() == string.Empty)
                            && d.TotalSol > 0
                            && d.FechaEmision >= desde && d.FechaEmision < hastaFin
                            && (prv == null || d.ProveedorCode == prv))
                .OrderBy(d => d.FechaEmision).ThenBy(d => d.ComprobantePagoCode).ThenBy(d => d.NumeroDocumento)
                .Select(d => new DocumentoAsientoMultipleResponse
                {
                    ComprobantePagoCode = d.ComprobantePagoCode,
                    NumeroDocumento = d.NumeroDocumento,
                    FechaEmision = d.FechaEmision,
                    ProveedorCode = d.ProveedorCode,
                    ProveedorRuc = d.Proveedor.DocumentNumber,
                    ProveedorNombre = d.Proveedor.LegalName,
                    MonedaCode = d.MonedaCode,
                    TotalSol = d.TotalSol
                })
                .ToListAsync(cancellationToken);
        }
    }
}
