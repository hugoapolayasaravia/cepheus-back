using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.UpdateConceptoAfectacion
{
    public class UpdateConceptoAfectacionCommandHandler : IRequestHandler<UpdateConceptoAfectacionCommand, ConceptoAfectacionResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateConceptoAfectacionCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ConceptoAfectacionResponse> Handle(UpdateConceptoAfectacionCommand request, CancellationToken cancellationToken)
        {
            var llave = request.Id;
            var current = await _uow.Rrhh.Catalogos.ConceptosAfectaciones.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Afectación de concepto {llave} no encontrado.");
            }

            var entidad = new ConceptoAfectacion
            {
                Id = request.Id,
                ConceptoCode = request.ConceptoCode.Trim(),
                Side = request.Side.Trim().ToUpper(),
                AfectoConceptoCode = request.AfectoConceptoCode.Trim(),
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.ConceptosAfectaciones.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.ConceptosAfectaciones.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(ConceptoAfectacionProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
