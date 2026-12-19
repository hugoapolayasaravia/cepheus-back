using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Feriados.ToggleFeriadoStatus
{
    public record ToggleFeriadoStatusCommand(int Id) : IRequest<bool>;
}
