using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.CreateConceptoTipoTrabajador
{
    public class CreateConceptoTipoTrabajadorCommandHandler : IRequestHandler<CreateConceptoTipoTrabajadorCommand, ConceptoTipoTrabajadorResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateConceptoTipoTrabajadorCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ConceptoTipoTrabajadorResponse> Handle(CreateConceptoTipoTrabajadorCommand request, CancellationToken cancellationToken)
        {
            var entidad = new ConceptoTipoTrabajador
            {
                TipoTrabajadorCode = request.TipoTrabajadorCode.Trim(),
                ConceptoCode = request.ConceptoCode.Trim(),
                AccountCode = string.IsNullOrWhiteSpace(request.AccountCode) ? null : request.AccountCode.Trim(),
                AnnexCode = string.IsNullOrWhiteSpace(request.AnnexCode) ? null : request.AnnexCode.Trim(),
                IsFixedIncome = request.IsFixedIncome,
                SortOrder = request.SortOrder,
                SecondarySortOrder = request.SecondarySortOrder,
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.ConceptosTiposTrabajador.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.ConceptosTiposTrabajador.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(ConceptoTipoTrabajadorProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
