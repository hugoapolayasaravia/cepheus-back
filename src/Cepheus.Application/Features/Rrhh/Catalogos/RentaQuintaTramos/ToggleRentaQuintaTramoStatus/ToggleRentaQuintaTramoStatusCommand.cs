using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.ToggleRentaQuintaTramoStatus
{
    public record ToggleRentaQuintaTramoStatusCommand(int Id) : IRequest<bool>;
}
