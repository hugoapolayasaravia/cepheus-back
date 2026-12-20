using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.UpdateHorarioSubArea
{
    public class UpdateHorarioSubAreaCommandHandler : IRequestHandler<UpdateHorarioSubAreaCommand, HorarioSubAreaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateHorarioSubAreaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<HorarioSubAreaResponse> Handle(UpdateHorarioSubAreaCommand request, CancellationToken cancellationToken)
        {
            var llave = request.Id;
            var current = await _uow.Rrhh.Catalogos.HorariosSubAreas.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Horario permitido por subárea {llave} no encontrado.");
            }

            var entidad = new HorarioSubArea
            {
                Id = request.Id,
                SubAreaCode = request.SubAreaCode.Trim(),
                HorarioCode = request.HorarioCode.Trim(),
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.HorariosSubAreas.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.HorariosSubAreas.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(HorarioSubAreaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
