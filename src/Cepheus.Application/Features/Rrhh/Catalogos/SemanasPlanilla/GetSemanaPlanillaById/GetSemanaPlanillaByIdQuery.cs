using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.GetSemanaPlanillaById
{
    public record GetSemanaPlanillaByIdQuery(int Id) : IRequest<SemanaPlanillaResponse>;
}
