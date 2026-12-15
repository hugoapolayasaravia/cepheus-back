using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.GetGuiasTransporteDocumento
{
    public class GetGuiasTransporteDocumentoQueryHandler
        : IRequestHandler<GetGuiasTransporteDocumentoQuery, List<GuiaTransporteResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetGuiasTransporteDocumentoQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<GuiaTransporteResponse>> Handle(
            GetGuiasTransporteDocumentoQuery request, CancellationToken cancellationToken)
        {
            var tdo = request.ComprobantePagoCode.Trim().ToUpperInvariant();
            var prv = request.ProveedorCode.Trim().ToUpperInvariant();
            var numero = request.NumeroDocumento.Trim();

            return await _uow.Contabilidad.Transacciones.DocumentoCompraGuiasTransporte.Query()
                .AsNoTracking()
                .Where(t => t.ComprobantePagoCode == tdo && t.ProveedorCode == prv && t.NumeroDocumento == numero)
                .OrderBy(t => t.FechaEmisionGuia).ThenBy(t => t.GuiaNumber)
                .Select(t => new GuiaTransporteResponse
                {
                    GuiaNumber = t.GuiaNumber,
                    PlantaCode = t.PlantaCode,
                    FechaEmision = t.FechaEmisionGuia,
                    ClienteCode = t.Guia.ClienteCode,
                    ClienteName = t.Guia.Cliente.Name,
                    TransportistaCode = t.TransportistaCode,
                    Motivo = t.Guia.Motive.ToString(),
                    Estado = t.Guia.Status.ToString()
                })
                .ToListAsync(cancellationToken);
        }
    }
}
