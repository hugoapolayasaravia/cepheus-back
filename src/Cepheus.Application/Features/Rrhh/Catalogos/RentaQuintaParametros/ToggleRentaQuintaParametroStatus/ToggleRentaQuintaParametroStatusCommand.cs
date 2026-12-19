using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.ToggleRentaQuintaParametroStatus
{
    public record ToggleRentaQuintaParametroStatusCommand(int Id) : IRequest<bool>;
}
