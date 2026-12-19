using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.ToggleConceptoTipoTrabajadorStatus
{
    public record ToggleConceptoTipoTrabajadorStatusCommand(int Id) : IRequest<bool>;
}
