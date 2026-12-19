using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.GetVariablePlanillaByCode
{
    public record GetVariablePlanillaByCodeQuery(string Code) : IRequest<VariablePlanillaResponse>;
}
