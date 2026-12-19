using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Feriados.UpdateFeriado
{
    public class UpdateFeriadoCommandHandler : IRequestHandler<UpdateFeriadoCommand, FeriadoResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateFeriadoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<FeriadoResponse> Handle(UpdateFeriadoCommand request, CancellationToken cancellationToken)
        {
            var llave = request.Id;
            var current = await _uow.Rrhh.Catalogos.Feriados.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Feriado {llave} no encontrado.");
            }

            var entidad = new Feriado
            {
                Id = request.Id,
                Date = request.Date.Date,
                Name = string.IsNullOrWhiteSpace(request.Name) ? null : request.Name.Trim(),
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.Feriados.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.Feriados.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(FeriadoProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
