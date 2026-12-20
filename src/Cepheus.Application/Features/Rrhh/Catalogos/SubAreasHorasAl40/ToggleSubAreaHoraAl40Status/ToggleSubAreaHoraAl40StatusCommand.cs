using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.ToggleSubAreaHoraAl40Status
{
    public record ToggleSubAreaHoraAl40StatusCommand(int Id) : IRequest<bool>;
}
