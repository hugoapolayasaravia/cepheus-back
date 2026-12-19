using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.ToggleTipoConceptoStatus
{
    public record ToggleTipoConceptoStatusCommand(string Code) : IRequest<bool>;
}
