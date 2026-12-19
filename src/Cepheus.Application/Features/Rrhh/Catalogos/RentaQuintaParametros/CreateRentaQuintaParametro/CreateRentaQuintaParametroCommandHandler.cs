using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.CreateRentaQuintaParametro
{
    public class CreateRentaQuintaParametroCommandHandler : IRequestHandler<CreateRentaQuintaParametroCommand, RentaQuintaParametroResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateRentaQuintaParametroCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<RentaQuintaParametroResponse> Handle(CreateRentaQuintaParametroCommand request, CancellationToken cancellationToken)
        {
            var entidad = new RentaQuintaParametro
            {
                Year = request.Year,
                TipoPlanillaCode = request.TipoPlanillaCode.Trim(),
                UitAmount = request.UitAmount,
                PeriodsPerYear = request.PeriodsPerYear,
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.RentaQuintaParametros.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.RentaQuintaParametros.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(RentaQuintaParametroProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
