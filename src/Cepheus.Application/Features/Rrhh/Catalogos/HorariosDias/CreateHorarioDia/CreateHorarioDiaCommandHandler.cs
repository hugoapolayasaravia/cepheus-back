using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.CreateHorarioDia
{
    public class CreateHorarioDiaCommandHandler : IRequestHandler<CreateHorarioDiaCommand, HorarioDiaResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateHorarioDiaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<HorarioDiaResponse> Handle(CreateHorarioDiaCommand request, CancellationToken cancellationToken)
        {
            var entidad = new HorarioDia
            {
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
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.HorariosDias.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.HorariosDias.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(HorarioDiaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
