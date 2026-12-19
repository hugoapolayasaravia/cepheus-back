using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.GetConceptoTipoTrabajadorById
{
    public class GetConceptoTipoTrabajadorByIdQueryHandler : IRequestHandler<GetConceptoTipoTrabajadorByIdQuery, ConceptoTipoTrabajadorResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetConceptoTipoTrabajadorByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ConceptoTipoTrabajadorResponse> Handle(GetConceptoTipoTrabajadorByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.ConceptosTiposTrabajador.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(ConceptoTipoTrabajadorProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Concepto por tipo de trabajador {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
