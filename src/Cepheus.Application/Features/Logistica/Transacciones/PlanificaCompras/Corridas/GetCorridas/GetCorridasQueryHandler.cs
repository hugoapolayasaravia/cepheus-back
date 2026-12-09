using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GetCorridas;

public sealed class GetCorridasQueryHandler : IRequestHandler<GetCorridasQuery, IReadOnlyList<PlaniCorridaResponse>>
{
    private readonly IUnitOfWork _uow;

    public GetCorridasQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<IReadOnlyList<PlaniCorridaResponse>> Handle(GetCorridasQuery request, CancellationToken ct)
    {
        var planta = PlaniRules.NormalizePlanta(request.PlantaCode);

        var filas = await _uow.Logistica.Transacciones.PlaniCorridas.Query().AsNoTracking()
            .Where(c => c.PlantaCode == planta)
            .OrderByDescending(c => c.PeriodCode).ThenByDescending(c => c.NumeroProceso)
            .ToListAsync(ct);

        return filas.Select(CorridaMapper.ToResponse).ToList();
    }
}
