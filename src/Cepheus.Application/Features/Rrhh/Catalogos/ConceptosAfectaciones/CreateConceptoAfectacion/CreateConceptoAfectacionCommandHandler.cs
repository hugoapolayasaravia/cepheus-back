using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.CreateConceptoAfectacion
{
    public class CreateConceptoAfectacionCommandHandler : IRequestHandler<CreateConceptoAfectacionCommand, ConceptoAfectacionResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateConceptoAfectacionCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ConceptoAfectacionResponse> Handle(CreateConceptoAfectacionCommand request, CancellationToken cancellationToken)
        {
            var entidad = new ConceptoAfectacion
            {
                ConceptoCode = request.ConceptoCode.Trim(),
                Side = request.Side.Trim().ToUpper(),
                AfectoConceptoCode = request.AfectoConceptoCode.Trim(),
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.ConceptosAfectaciones.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.ConceptosAfectaciones.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(ConceptoAfectacionProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
