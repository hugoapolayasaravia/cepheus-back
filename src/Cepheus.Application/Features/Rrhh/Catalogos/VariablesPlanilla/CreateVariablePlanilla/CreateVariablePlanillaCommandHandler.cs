using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.CreateVariablePlanilla
{
    public class CreateVariablePlanillaCommandHandler : IRequestHandler<CreateVariablePlanillaCommand, VariablePlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateVariablePlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<VariablePlanillaResponse> Handle(CreateVariablePlanillaCommand request, CancellationToken cancellationToken)
        {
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
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.VariablesPlanilla.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.VariablesPlanilla.Query()
                .AsNoTracking()
                .Where(t => t.Code == entidad.Code)
                .Select(VariablePlanillaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
