using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.UpdateSubAreaHoraAl40
{
    public class UpdateSubAreaHoraAl40CommandHandler : IRequestHandler<UpdateSubAreaHoraAl40Command, SubAreaHoraAl40Response>
    {
        private readonly IUnitOfWork _uow;

        public UpdateSubAreaHoraAl40CommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SubAreaHoraAl40Response> Handle(UpdateSubAreaHoraAl40Command request, CancellationToken cancellationToken)
        {
            var llave = request.Id;
            var current = await _uow.Rrhh.Catalogos.SubAreasHorasAl40.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Regla de horas al 40 % {llave} no encontrado.");
            }

            var entidad = new SubAreaHoraAl40
            {
                Id = request.Id,
                SubAreaCode = request.SubAreaCode.Trim(),
                StartTime = request.StartTime.Trim(),
                EndTime = string.IsNullOrWhiteSpace(request.EndTime) ? null : request.EndTime.Trim(),
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.SubAreasHorasAl40.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.SubAreasHorasAl40.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(SubAreaHoraAl40Projection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
