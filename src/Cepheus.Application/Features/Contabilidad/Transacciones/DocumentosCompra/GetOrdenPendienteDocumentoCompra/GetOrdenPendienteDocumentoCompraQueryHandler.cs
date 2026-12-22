using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.GetOrdenPendienteDocumentoCompra
{
    public class GetOrdenPendienteDocumentoCompraQueryHandler
        : IRequestHandler<GetOrdenPendienteDocumentoCompraQuery, OrdenPendienteResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetOrdenPendienteDocumentoCompraQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<OrdenPendienteResponse> Handle(
            GetOrdenPendienteDocumentoCompraQuery request, CancellationToken cancellationToken)
        {
            if (!System.Enum.TryParse<ProcedenciaDocumentoCompra>(request.Procedencia, true, out var procedencia)
                || procedencia == ProcedenciaDocumentoCompra.CompraDirecta)
            {
                throw new InvalidOperationException("La procedencia debe ser OrdenCompra u OrdenServicio.");
            }

            return await DocumentoCompraOrdenService.GetPendienteAsync(
                _uow, procedencia, request.PlantaCode, request.Code, request.Fecha, cancellationToken);
        }
    }
}
