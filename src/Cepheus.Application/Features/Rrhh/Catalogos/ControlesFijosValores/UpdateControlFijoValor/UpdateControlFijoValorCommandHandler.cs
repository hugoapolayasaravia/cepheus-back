using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.UpdateControlFijoValor
{
    public class UpdateControlFijoValorCommandHandler : IRequestHandler<UpdateControlFijoValorCommand, ControlFijoValorResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateControlFijoValorCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ControlFijoValorResponse> Handle(UpdateControlFijoValorCommand request, CancellationToken cancellationToken)
        {
            var current = await _uow.Rrhh.Catalogos.ControlesFijosValores.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Valor de control fijo {request.Id} no encontrado.");
            }

            var entidad = new ControlFijoValor
            {
                Id = request.Id,
                ControlFijoCode = request.ControlFijoCode.Trim(),
                Value = request.Value,
                ValidFrom = request.ValidFrom.Date,
                ValidTo = request.ValidTo?.Date,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.ControlesFijosValores.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.ControlesFijosValores.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(ControlFijoValorProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
