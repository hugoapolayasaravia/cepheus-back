using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.CreateControlFijoValor
{
    public class CreateControlFijoValorCommandHandler : IRequestHandler<CreateControlFijoValorCommand, ControlFijoValorResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateControlFijoValorCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ControlFijoValorResponse> Handle(CreateControlFijoValorCommand request, CancellationToken cancellationToken)
        {
            var entidad = new ControlFijoValor
            {
                ControlFijoCode = request.ControlFijoCode.Trim(),
                Value = request.Value,
                ValidFrom = request.ValidFrom.Date,
                ValidTo = request.ValidTo?.Date,
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.ControlesFijosValores.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.ControlesFijosValores.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(ControlFijoValorProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
