using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.ToggleSubAreaStatus
{
    public record ToggleSubAreaStatusCommand(string Code) : IRequest<bool>;
}
