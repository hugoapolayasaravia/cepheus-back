using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.CreateRentaQuintaTramo
{
    public class CreateRentaQuintaTramoCommandHandler : IRequestHandler<CreateRentaQuintaTramoCommand, RentaQuintaTramoResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateRentaQuintaTramoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<RentaQuintaTramoResponse> Handle(CreateRentaQuintaTramoCommand request, CancellationToken cancellationToken)
        {
            var entidad = new RentaQuintaTramo
            {
                Year = request.Year,
                Sequence = request.Sequence,
                FromUit = request.FromUit,
                ToUit = request.ToUit,
                Rate = request.Rate,
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.RentaQuintaTramos.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.RentaQuintaTramos.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(RentaQuintaTramoProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
