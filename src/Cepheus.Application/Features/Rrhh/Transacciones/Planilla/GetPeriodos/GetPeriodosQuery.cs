using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.GetPeriodos
{
    /// <summary>Semanas o meses que se pueden elegir según el tipo de trabajador.</summary>
    public record GetPeriodosQuery(int Year, string? TipoTrabajadorCode) : IRequest<PeriodosResult>;

    public record PeriodosResult(bool Mensual, IReadOnlyList<PeriodoItem> Periodos);

    public record PeriodoItem(string Code, DateTime StartDate, DateTime EndDate);

    public class GetPeriodosQueryHandler : IRequestHandler<GetPeriodosQuery, PeriodosResult>
    {
        private readonly IUnitOfWork _uow;

        public GetPeriodosQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PeriodosResult> Handle(GetPeriodosQuery request, CancellationToken cancellationToken)
        {
            var tipo = (request.TipoTrabajadorCode ?? string.Empty).Trim().ToUpper();
            var year = request.Year;

            if (tipo.Length > 0 && await PeriodoPlanilla.EsMensualAsync(_uow, tipo, cancellationToken))
                return new PeriodosResult(true, Enumerable.Range(1, 12)
                    .Select(m => PeriodoPlanilla.DelMes(year, m))
                    .Select(p => new PeriodoItem(p.Code, p.StartDate, p.EndDate))
                    .ToList());

            var semanas = await _uow.Rrhh.Catalogos.SemanasPlanilla.Query().AsNoTracking()
                .Where(s => s.Year == year && s.IsActive)
                .OrderBy(s => s.Code)
                .Select(s => new PeriodoItem(s.Code, s.StartDate, s.EndDate))
                .ToListAsync(cancellationToken);
            return new PeriodosResult(false, semanas);
        }
    }
}
