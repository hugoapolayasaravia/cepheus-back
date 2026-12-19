using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.UpdateVariablePlanilla
{
    public class UpdateVariablePlanillaCommandHandler : IRequestHandler<UpdateVariablePlanillaCommand, VariablePlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateVariablePlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<VariablePlanillaResponse> Handle(UpdateVariablePlanillaCommand request, CancellationToken cancellationToken)
        {
            var llave = request.Code.Trim().ToUpper();
            var current = await _uow.Rrhh.Catalogos.VariablesPlanilla.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Variable de planilla {llave} no encontrado.");
            }

            var entidad = new VariablePlanilla
            {
                Code = request.Code.Trim().ToUpper(),
                Name = request.Name.Trim(),
                Kind = request.Kind.Trim().ToUpper(),
                Value = request.Value,
                ConceptType = string.IsNullOrWhiteSpace(request.ConceptType) ? null : request.ConceptType.Trim().ToUpper(),
                Definition = string.IsNullOrWhiteSpace(request.Definition) ? null : request.Definition.Trim(),
                AvailableInPayroll = request.AvailableInPayroll,
                AvailableInCts = request.AvailableInCts,
                AvailableInGratification = request.AvailableInGratification,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.VariablesPlanilla.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.VariablesPlanilla.Query()
                .AsNoTracking()
                .Where(t => t.Code == entidad.Code)
                .Select(VariablePlanillaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
