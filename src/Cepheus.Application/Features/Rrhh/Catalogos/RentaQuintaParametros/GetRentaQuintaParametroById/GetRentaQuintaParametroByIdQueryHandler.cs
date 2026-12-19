using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.GetRentaQuintaParametroById
{
    public class GetRentaQuintaParametroByIdQueryHandler : IRequestHandler<GetRentaQuintaParametroByIdQuery, RentaQuintaParametroResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetRentaQuintaParametroByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<RentaQuintaParametroResponse> Handle(GetRentaQuintaParametroByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.RentaQuintaParametros.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(RentaQuintaParametroProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Parámetro de renta de 5ta {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
