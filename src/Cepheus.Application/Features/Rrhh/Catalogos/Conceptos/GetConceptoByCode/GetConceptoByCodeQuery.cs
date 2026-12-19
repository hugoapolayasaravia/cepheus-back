using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.GetConceptoByCode
{
    public record GetConceptoByCodeQuery(string Code) : IRequest<ConceptoResponse>;
}
