using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.Common;
using Cepheus.Domain.Logistica.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.GetOrdenServicioReferencia;

public sealed class GetOrdenServicioReferenciaQueryHandler : IRequestHandler<GetOrdenServicioReferenciaQuery, OrdenServicioResponse>
{
    private readonly IUnitOfWork _uow;

    public GetOrdenServicioReferenciaQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<OrdenServicioResponse> Handle(GetOrdenServicioReferenciaQuery request, CancellationToken ct)
    {
        var planta = OrdenServicioRules.Normalize(request.PlantaCode);
        var proveedor = OrdenServicioRules.Normalize(request.ProveedorCode);
        var numero = request.NumeroDocumento.Trim();

        var code = await _uow.Logistica.Transacciones.OrdenesServicio.Query()
            .AsNoTracking()
            .Where(x => x.PlantaCode == planta
                        && x.ComprobantePagoCode == request.ComprobantePagoReferenciaCode
                        && x.ProveedorCode == proveedor
                        && x.NumeroDocumento == numero
                        && x.Estado != EstadoOrdenServicio.Anulado)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => x.Code)
            .FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException("No se encontró una Orden de Servicio vigente para el documento indicado.");

        return await OrdenServicioReader.GetAsync(_uow, planta, code, ct);
    }
}
