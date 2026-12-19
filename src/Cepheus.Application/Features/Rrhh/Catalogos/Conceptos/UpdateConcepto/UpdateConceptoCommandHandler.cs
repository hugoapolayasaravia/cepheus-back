using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.UpdateConcepto
{
    public class UpdateConceptoCommandHandler : IRequestHandler<UpdateConceptoCommand, ConceptoResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateConceptoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ConceptoResponse> Handle(UpdateConceptoCommand request, CancellationToken cancellationToken)
        {
            var llave = request.Code.Trim().ToUpper();
            var current = await _uow.Rrhh.Catalogos.Conceptos.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Concepto {llave} no encontrado.");
            }

            var entidad = new Concepto
            {
                Code = request.Code.Trim().ToUpper(),
                Name = request.Name.Trim(),
                ShortName = string.IsNullOrWhiteSpace(request.ShortName) ? null : request.ShortName.Trim(),
                AffectsCts = request.AffectsCts,
                AffectsVacation = request.AffectsVacation,
                AffectsGratification = request.AffectsGratification,
                IsProfitShare = request.IsProfitShare,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.Conceptos.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.Conceptos.Query()
                .AsNoTracking()
                .Where(t => t.Code == entidad.Code)
                .Select(ConceptoProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
