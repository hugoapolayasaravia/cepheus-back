using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.UpdateSubAreaRefrigerio
{
    public class UpdateSubAreaRefrigerioCommandHandler : IRequestHandler<UpdateSubAreaRefrigerioCommand, SubAreaRefrigerioResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateSubAreaRefrigerioCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SubAreaRefrigerioResponse> Handle(UpdateSubAreaRefrigerioCommand request, CancellationToken cancellationToken)
        {
            var llave = request.Id;
            var current = await _uow.Rrhh.Catalogos.SubAreasRefrigerios.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Refrigerio por subárea {llave} no encontrado.");
            }

            var entidad = new SubAreaRefrigerio
            {
                Id = request.Id,
                SubAreaCode = request.SubAreaCode.Trim(),
                TipoTrabajadorCode = request.TipoTrabajadorCode.Trim(),
                HasLunch = request.HasLunch,
                LunchMinutes = request.LunchMinutes,
                HasDinner = request.HasDinner,
                DinnerMinutes = request.DinnerMinutes,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.SubAreasRefrigerios.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.SubAreasRefrigerios.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(SubAreaRefrigerioProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
