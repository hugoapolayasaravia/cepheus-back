using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.GetFiltros;

public sealed class GetFiltrosQueryHandler : IRequestHandler<GetFiltrosQuery, IReadOnlyList<PlaniFiltroResponse>>
{
    private readonly IUnitOfWork _uow;

    public GetFiltrosQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<IReadOnlyList<PlaniFiltroResponse>> Handle(GetFiltrosQuery request, CancellationToken ct)
    {
        var planta = PlaniRules.NormalizePlanta(request.PlantaCode);

        var filas = await _uow.Logistica.Transacciones.PlaniFiltros.Query().AsNoTracking()
            .Where(f => f.PlantaCode == planta)
            .OrderByDescending(f => f.IsActive).ThenBy(f => f.Nombre)
            .ToListAsync(ct);

        return filas.Select(FiltroMapper.ToResponse).ToList();
    }
}
