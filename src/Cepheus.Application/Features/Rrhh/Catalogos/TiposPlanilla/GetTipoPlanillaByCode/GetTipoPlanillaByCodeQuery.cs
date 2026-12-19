using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.GetTipoPlanillaByCode
{
    public record GetTipoPlanillaByCodeQuery(string Code) : IRequest<TipoPlanillaResponse>;
}
