using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.UpdateHorarioDia
{
    public class UpdateHorarioDiaCommandHandler : IRequestHandler<UpdateHorarioDiaCommand, HorarioDiaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateHorarioDiaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<HorarioDiaResponse> Handle(UpdateHorarioDiaCommand request, CancellationToken cancellationToken)
        {
            var llave = request.Id;
            var current = await _uow.Rrhh.Catalogos.HorariosDias.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Día de horario {llave} no encontrado.");
            }

            var entidad = new HorarioDia
            {
                Id = request.Id,
                HorarioCode = request.HorarioCode.Trim(),
                WeekDay = request.WeekDay,
                IsRestDay = request.IsRestDay,
                EntryTime = string.IsNullOrWhiteSpace(request.EntryTime) ? null : request.EntryTime.Trim(),
                ExitTime = string.IsNullOrWhiteSpace(request.ExitTime) ? null : request.ExitTime.Trim(),
                LunchStart = string.IsNullOrWhiteSpace(request.LunchStart) ? null : request.LunchStart.Trim(),
                LunchEnd = string.IsNullOrWhiteSpace(request.LunchEnd) ? null : request.LunchEnd.Trim(),
                DinnerStart = string.IsNullOrWhiteSpace(request.DinnerStart) ? null : request.DinnerStart.Trim(),
                DinnerEnd = string.IsNullOrWhiteSpace(request.DinnerEnd) ? null : request.DinnerEnd.Trim(),
                ToleranceMinutes = request.ToleranceMinutes,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.HorariosDias.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.HorariosDias.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(HorarioDiaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
