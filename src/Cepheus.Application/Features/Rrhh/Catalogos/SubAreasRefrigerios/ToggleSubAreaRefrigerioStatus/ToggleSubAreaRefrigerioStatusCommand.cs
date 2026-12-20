using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.ToggleSubAreaRefrigerioStatus
{
    public record ToggleSubAreaRefrigerioStatusCommand(int Id) : IRequest<bool>;
}
