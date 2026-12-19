using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.ToggleAfpTasaStatus
{
    public record ToggleAfpTasaStatusCommand(int Id) : IRequest<bool>;
}
