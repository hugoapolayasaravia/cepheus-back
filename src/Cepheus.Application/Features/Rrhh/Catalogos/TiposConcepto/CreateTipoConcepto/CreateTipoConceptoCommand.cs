using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.CreateTipoConcepto
{
    public record CreateTipoConceptoCommand(
        string Code,
        string Name
    ) : IRequest<TipoConceptoResponse>;
}
