using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.UpdateTipoConcepto
{
    public record UpdateTipoConceptoCommand(
        string Code,
        string Name,
        byte[] RowVersion
    ) : IRequest<TipoConceptoResponse>;
}
