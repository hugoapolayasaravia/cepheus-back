using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.UpdateTipoPlanilla
{
    public class UpdateTipoPlanillaCommandHandler : IRequestHandler<UpdateTipoPlanillaCommand, TipoPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateTipoPlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TipoPlanillaResponse> Handle(UpdateTipoPlanillaCommand request, CancellationToken cancellationToken)
        {
            var current = await _uow.Rrhh.Catalogos.TiposPlanilla.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code == request.Code, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Tipo de planilla {request.Code} no encontrado.");
            }

            var entidad = new TipoPlanilla
            {
                Code = request.Code,
                Name = request.Name.Trim(),
                HoursPerPeriod = request.HoursPerPeriod,
                DaysPerPeriod = request.DaysPerPeriod,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.TiposPlanilla.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return CreateTipoPlanilla.CreateTipoPlanillaCommandHandler.Map(entidad);
        }
    }
}
