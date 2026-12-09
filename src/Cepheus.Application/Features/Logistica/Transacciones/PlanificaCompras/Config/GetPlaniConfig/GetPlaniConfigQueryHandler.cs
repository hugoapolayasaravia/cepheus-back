using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Config.GetPlaniConfig;

public sealed class GetPlaniConfigQueryHandler : IRequestHandler<GetPlaniConfigQuery, IReadOnlyList<PlaniConfigResponse>>
{
    private readonly IUnitOfWork _uow;

    public GetPlaniConfigQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<IReadOnlyList<PlaniConfigResponse>> Handle(GetPlaniConfigQuery request, CancellationToken ct) =>
        await _uow.Logistica.Transacciones.PlaniConfigs.Query().AsNoTracking()
            .OrderBy(c => c.Grupo).ThenBy(c => c.Code)
            .Select(c => new PlaniConfigResponse(c.Code, c.Descripcion, c.Valor, c.TipoDato, c.Grupo, c.Editable))
            .ToListAsync(ct);
}
