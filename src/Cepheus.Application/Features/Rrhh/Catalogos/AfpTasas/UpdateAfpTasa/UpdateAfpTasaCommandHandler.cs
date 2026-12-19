using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.UpdateAfpTasa
{
    public class UpdateAfpTasaCommandHandler : IRequestHandler<UpdateAfpTasaCommand, AfpTasaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateAfpTasaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<AfpTasaResponse> Handle(UpdateAfpTasaCommand request, CancellationToken cancellationToken)
        {
            var current = await _uow.Rrhh.Catalogos.AfpTasas.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Tasa de afp {request.Id} no encontrado.");
            }

            var entidad = new AfpTasa
            {
                Id = request.Id,
                AfpCode = request.AfpCode.Trim(),
                ValidFrom = request.ValidFrom.Date,
                ValidTo = request.ValidTo?.Date,
                MandatoryContribution = request.MandatoryContribution,
                DisabilityInsurance = request.DisabilityInsurance,
                VariableCommission = request.VariableCommission,
                FixedCommission = request.FixedCommission,
                BalanceCommission = request.BalanceCommission,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.AfpTasas.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.AfpTasas.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(AfpTasaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
