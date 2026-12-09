using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Maestros.ControlCierres.Common;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Periodos.GetPeriodosPendientes;

public sealed class GetPeriodosPendientesQueryHandler
    : IRequestHandler<GetPeriodosPendientesQuery, IReadOnlyList<PeriodoPlanificableResponse>>
{
    private readonly IUnitOfWork _uow;

    public GetPeriodosPendientesQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<IReadOnlyList<PeriodoPlanificableResponse>> Handle(
        GetPeriodosPendientesQuery request, CancellationToken ct)
    {
        var planta = PlaniRules.NormalizePlanta(request.PlantaCode);

        var ultimoCierre = await _uow.Logistica.Maestros.ControlCierres.Query().AsNoTracking()
            .Where(c => c.PlantaCode == planta)
            .OrderByDescending(c => c.PeriodCode)
            .Select(c => c.PeriodCode)
            .FirstOrDefaultAsync(ct);

        if (ultimoCierre is null)
            return Array.Empty<PeriodoPlanificableResponse>();

        var periodo = ControlCierreRules.NextPeriod(ultimoCierre);
        var metodo = PlaniRules.NormalizeCsv(request.Metodo);

        var yaPlanificado = await _uow.Logistica.Transacciones.PlaniCorridas.Query().AsNoTracking()
            .AnyAsync(c => c.PlantaCode == planta
                           && c.PeriodCode == periodo
                           && (metodo == null || c.FiltroMetodo == metodo), ct);

        if (yaPlanificado)
            return Array.Empty<PeriodoPlanificableResponse>();

        return new[]
        {
            new PeriodoPlanificableResponse(
                periodo, periodo[..4], periodo[4..], PlaniRules.NombreMes(periodo), PlaniRules.FechaCierreDe(periodo))
        };
    }
}
