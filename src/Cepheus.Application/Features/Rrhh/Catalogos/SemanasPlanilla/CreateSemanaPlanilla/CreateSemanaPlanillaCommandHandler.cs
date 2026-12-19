using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.CreateSemanaPlanilla
{
    public class CreateSemanaPlanillaCommandHandler : IRequestHandler<CreateSemanaPlanillaCommand, SemanaPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateSemanaPlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SemanaPlanillaResponse> Handle(CreateSemanaPlanillaCommand request, CancellationToken cancellationToken)
        {
            var entidad = new SemanaPlanilla
            {
                Year = request.Year,
                Code = request.Code.Trim(),
                StartDate = request.StartDate.Date,
                EndDate = request.EndDate.Date,
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.SemanasPlanilla.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.SemanasPlanilla.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(SemanaPlanillaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
