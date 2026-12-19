using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.UpdateConceptoTipoTrabajador
{
    public class UpdateConceptoTipoTrabajadorCommandHandler : IRequestHandler<UpdateConceptoTipoTrabajadorCommand, ConceptoTipoTrabajadorResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateConceptoTipoTrabajadorCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ConceptoTipoTrabajadorResponse> Handle(UpdateConceptoTipoTrabajadorCommand request, CancellationToken cancellationToken)
        {
            var llave = request.Id;
            var current = await _uow.Rrhh.Catalogos.ConceptosTiposTrabajador.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Concepto por tipo de trabajador {llave} no encontrado.");
            }

            var entidad = new ConceptoTipoTrabajador
            {
                Id = request.Id,
                TipoTrabajadorCode = request.TipoTrabajadorCode.Trim(),
                ConceptoCode = request.ConceptoCode.Trim(),
                AccountCode = string.IsNullOrWhiteSpace(request.AccountCode) ? null : request.AccountCode.Trim(),
                AnnexCode = string.IsNullOrWhiteSpace(request.AnnexCode) ? null : request.AnnexCode.Trim(),
                IsFixedIncome = request.IsFixedIncome,
                SortOrder = request.SortOrder,
                SecondarySortOrder = request.SecondarySortOrder,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.ConceptosTiposTrabajador.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.ConceptosTiposTrabajador.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(ConceptoTipoTrabajadorProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
