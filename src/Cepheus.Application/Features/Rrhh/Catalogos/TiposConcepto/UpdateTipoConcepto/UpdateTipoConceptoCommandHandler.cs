using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.UpdateTipoConcepto
{
    public class UpdateTipoConceptoCommandHandler : IRequestHandler<UpdateTipoConceptoCommand, TipoConceptoResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateTipoConceptoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TipoConceptoResponse> Handle(UpdateTipoConceptoCommand request, CancellationToken cancellationToken)
        {
            var current = await _uow.Rrhh.Catalogos.TiposConcepto.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code == request.Code, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Tipo de concepto {request.Code} no encontrado.");
            }

            var entidad = new TipoConcepto
            {
                Code = request.Code,
                Name = request.Name.Trim(),
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.TiposConcepto.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return CreateTipoConcepto.CreateTipoConceptoCommandHandler.Map(entidad);
        }
    }
}
