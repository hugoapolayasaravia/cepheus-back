using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.GetFormulaPlanillaByCode
{
    public record GetFormulaPlanillaByCodeQuery(string Code) : IRequest<FormulaPlanillaResponse>;
}
