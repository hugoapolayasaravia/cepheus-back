using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.UpdateTopeHorasOrdinarias
{
    public class UpdateTopeHorasOrdinariasCommandHandler : IRequestHandler<UpdateTopeHorasOrdinariasCommand, TopeHorasOrdinariasResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateTopeHorasOrdinariasCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TopeHorasOrdinariasResponse> Handle(UpdateTopeHorasOrdinariasCommand request, CancellationToken cancellationToken)
        {
            var current = await _uow.Rrhh.Catalogos.TopesHorasOrdinarias.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code == request.Code, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Tope de horas ordinarias {request.Code} no encontrado.");
            }

            var entidad = new TopeHorasOrdinarias
            {
                Code = request.Code,
                Name = request.Name.Trim(),
                Hours = request.Hours,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.TopesHorasOrdinarias.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return CreateTopeHorasOrdinarias.CreateTopeHorasOrdinariasCommandHandler.Map(entidad);
        }
    }
}
