using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.UpdateSemanaPlanilla
{
    public class UpdateSemanaPlanillaCommandHandler : IRequestHandler<UpdateSemanaPlanillaCommand, SemanaPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateSemanaPlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SemanaPlanillaResponse> Handle(UpdateSemanaPlanillaCommand request, CancellationToken cancellationToken)
        {
            var llave = request.Id;
            var current = await _uow.Rrhh.Catalogos.SemanasPlanilla.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Semana de planilla {llave} no encontrado.");
            }

            var entidad = new SemanaPlanilla
            {
                Id = request.Id,
                Year = request.Year,
                Code = request.Code.Trim(),
                StartDate = request.StartDate.Date,
                EndDate = request.EndDate.Date,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.SemanasPlanilla.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.SemanasPlanilla.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(SemanaPlanillaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
