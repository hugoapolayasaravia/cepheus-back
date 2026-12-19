using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.UpdateMotivoDia
{
    public class UpdateMotivoDiaCommandHandler : IRequestHandler<UpdateMotivoDiaCommand, MotivoDiaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateMotivoDiaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<MotivoDiaResponse> Handle(UpdateMotivoDiaCommand request, CancellationToken cancellationToken)
        {
            var current = await _uow.Rrhh.Catalogos.MotivosDia.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code == request.Code, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Motivo de día {request.Code} no encontrado.");
            }

            var entidad = new MotivoDia
            {
                Code = request.Code,
                Name = request.Name.Trim(),
                Abbreviation = request.Abbreviation.Trim(),
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.MotivosDia.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return CreateMotivoDia.CreateMotivoDiaCommandHandler.Map(entidad);
        }
    }
}
