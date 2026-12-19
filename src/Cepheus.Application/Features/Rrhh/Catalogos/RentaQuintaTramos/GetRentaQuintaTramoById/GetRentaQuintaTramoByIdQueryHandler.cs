using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.GetRentaQuintaTramoById
{
    public class GetRentaQuintaTramoByIdQueryHandler : IRequestHandler<GetRentaQuintaTramoByIdQuery, RentaQuintaTramoResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetRentaQuintaTramoByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<RentaQuintaTramoResponse> Handle(GetRentaQuintaTramoByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.RentaQuintaTramos.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(RentaQuintaTramoProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Tramo de renta de 5ta {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
