using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.GetTipoConceptoByCode
{
    public record GetTipoConceptoByCodeQuery(string Code) : IRequest<TipoConceptoResponse>;
}
