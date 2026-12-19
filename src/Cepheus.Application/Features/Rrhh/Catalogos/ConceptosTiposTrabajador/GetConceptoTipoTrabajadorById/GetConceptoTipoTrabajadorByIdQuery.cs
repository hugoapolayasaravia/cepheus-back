using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.GetConceptoTipoTrabajadorById
{
    public record GetConceptoTipoTrabajadorByIdQuery(int Id) : IRequest<ConceptoTipoTrabajadorResponse>;
}
