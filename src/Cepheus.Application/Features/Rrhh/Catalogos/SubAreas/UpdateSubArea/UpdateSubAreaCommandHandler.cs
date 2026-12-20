using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.UpdateSubArea
{
    public class UpdateSubAreaCommandHandler : IRequestHandler<UpdateSubAreaCommand, SubAreaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateSubAreaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SubAreaResponse> Handle(UpdateSubAreaCommand request, CancellationToken cancellationToken)
        {
            var llave = request.Code.Trim().ToUpper();
            var current = await _uow.Rrhh.Catalogos.SubAreas.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Subárea de trabajo {llave} no encontrado.");
            }

            var entidad = new SubArea
            {
                Code = request.Code.Trim(),
                Name = request.Name.Trim(),
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.SubAreas.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.SubAreas.Query()
                .AsNoTracking()
                .Where(t => t.Code == entidad.Code)
                .Select(SubAreaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
