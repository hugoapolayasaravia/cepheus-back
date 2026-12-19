using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.UpdateControlFijo
{
    public class UpdateControlFijoCommandHandler : IRequestHandler<UpdateControlFijoCommand, ControlFijoResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateControlFijoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ControlFijoResponse> Handle(UpdateControlFijoCommand request, CancellationToken cancellationToken)
        {
            var current = await _uow.Rrhh.Catalogos.ControlesFijos.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code == request.Code, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Control fijo {request.Code} no encontrado.");
            }

            var entidad = new ControlFijo
            {
                Code = request.Code,
                Name = request.Name.Trim(),
                CalculationType = request.CalculationType.Trim().ToUpper(),
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.ControlesFijos.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return CreateControlFijo.CreateControlFijoCommandHandler.Map(entidad);
        }
    }
}
