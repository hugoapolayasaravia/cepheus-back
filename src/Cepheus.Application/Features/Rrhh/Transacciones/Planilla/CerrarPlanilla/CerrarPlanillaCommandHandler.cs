using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Rrhh.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.CerrarPlanilla
{
    public class CerrarPlanillaCommandHandler : IRequestHandler<CerrarPlanillaCommand, Unit>
    {
        private readonly IUnitOfWork _uow;

        public CerrarPlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Unit> Handle(CerrarPlanillaCommand request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = (request.WeekCode ?? string.Empty).Trim();
            var tipo = (request.TipoTrabajadorCode ?? string.Empty).Trim().ToUpper();

            var repo = _uow.Rrhh.Transacciones.PlanillaCierres;
            var cierre = await repo.Query()
                .FirstOrDefaultAsync(c => c.Year == year && c.WeekCode == week && c.TipoTrabajadorCode == tipo,
                    cancellationToken);

            if (request.Cerrada)
            {
                if (cierre is not null)
                    throw new InvalidOperationException("La semana ya está cerrada.");

                var procesada = await _uow.Rrhh.Transacciones.PlanillasTrabajador.Query()
                    .AnyAsync(p => p.Year == year && p.WeekCode == week && p.TipoTrabajadorCode == tipo,
                        cancellationToken);
                if (!procesada)
                    throw new InvalidOperationException("No se puede cerrar una semana sin planilla procesada.");

                await repo.AddAsync(
                    new PlanillaCierre { Year = year, WeekCode = week, TipoTrabajadorCode = tipo }, cancellationToken);
            }
            else
            {
                if (cierre is null)
                    throw new InvalidOperationException("La semana no está cerrada.");

                if (!string.IsNullOrWhiteSpace(cierre.AsientoContable))
                    throw new InvalidOperationException(
                        $"La semana tiene el asiento contable {cierre.AsientoContable.Trim()}. Anúlelo antes de reabrir.");

                repo.Remove(cierre);
            }

            // Las cuotas de préstamo que entraron en el cálculo quedan descontadas; al reabrir vuelven a pendientes.
            var personas = await _uow.Rrhh.Transacciones.PlanillasTrabajador.Query()
                .Where(p => p.Year == year && p.WeekCode == week && p.TipoTrabajadorCode == tipo)
                .Select(p => p.TrabajadorCode)
                .ToListAsync(cancellationToken);
            var cuotas = await _uow.Rrhh.Transacciones.PrestamoCuotas.Query()
                .Where(c => c.Year == year && c.WeekCode == week && c.EnPlanilla && !c.ACuenta
                            && personas.Contains(c.Prestamo!.TrabajadorCode))
                .ToListAsync(cancellationToken);
            foreach (var cuota in cuotas) cuota.Descontada = request.Cerrada;

            await _uow.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
