using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.CreateConcepto
{
    public class CreateConceptoCommandHandler : IRequestHandler<CreateConceptoCommand, ConceptoResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateConceptoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ConceptoResponse> Handle(CreateConceptoCommand request, CancellationToken cancellationToken)
        {
            var entidad = new Concepto
            {
                Code = request.Code.Trim().ToUpper(),
                Name = request.Name.Trim(),
                ShortName = string.IsNullOrWhiteSpace(request.ShortName) ? null : request.ShortName.Trim(),
                AffectsCts = request.AffectsCts,
                AffectsVacation = request.AffectsVacation,
                AffectsGratification = request.AffectsGratification,
                IsProfitShare = request.IsProfitShare,
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.Conceptos.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.Conceptos.Query()
                .AsNoTracking()
                .Where(t => t.Code == entidad.Code)
                .Select(ConceptoProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
