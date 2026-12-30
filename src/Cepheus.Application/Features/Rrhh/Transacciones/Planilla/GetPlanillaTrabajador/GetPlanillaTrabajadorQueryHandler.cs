using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.GetPlanillaTrabajador
{
    public class GetPlanillaTrabajadorQueryHandler : IRequestHandler<GetPlanillaTrabajadorQuery, PlanillaDetalle>
    {
        private readonly IUnitOfWork _uow;

        public GetPlanillaTrabajadorQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PlanillaDetalle> Handle(GetPlanillaTrabajadorQuery request, CancellationToken cancellationToken)
        {
            var week = (request.WeekCode ?? string.Empty).Trim();
            var code = (request.TrabajadorCode ?? string.Empty).Trim().ToUpper();

            var p = await _uow.Rrhh.Transacciones.PlanillasTrabajador.Query().AsNoTracking()
                        .Include(x => x.Lineas)
                        .Include(x => x.Trabajador)
                        .FirstOrDefaultAsync(x => x.Year == request.Year && x.WeekCode == week && x.TrabajadorCode == code,
                            cancellationToken)
                    ?? throw new KeyNotFoundException("La persona no tiene planilla procesada en esa semana.");

            var codes = p.Lineas.Select(l => l.ConceptoCode).ToList();
            var nombres = (await _uow.Rrhh.Catalogos.Conceptos.Query().AsNoTracking()
                    .Where(c => codes.Contains(c.Code))
                    .Select(c => new { c.Code, c.Name })
                    .ToListAsync(cancellationToken))
                .ToDictionary(c => c.Code, c => c.Name);

            var nombre = string.Join(' ', new[] { p.Trabajador.PaternalSurname, p.Trabajador.MaternalSurname, p.Trabajador.FirstNames }
                .Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!.Trim()));

            return new PlanillaDetalle(
                p.TrabajadorCode, nombre, p.SueldoBasico,
                p.TotalIngresos, p.TotalDescuentos, p.TotalAportes, p.Neto,
                p.Lineas.OrderBy(l => l.ConceptoCode)
                    .Select(l => new PlanillaDetalleLinea(l.ConceptoCode, nombres.GetValueOrDefault(l.ConceptoCode) ?? l.ConceptoCode, l.Amount))
                    .ToList());
        }
    }
}
