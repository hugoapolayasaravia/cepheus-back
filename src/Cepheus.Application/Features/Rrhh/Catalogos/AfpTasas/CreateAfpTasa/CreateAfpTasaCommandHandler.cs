using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.CreateAfpTasa
{
    public class CreateAfpTasaCommandHandler : IRequestHandler<CreateAfpTasaCommand, AfpTasaResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateAfpTasaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<AfpTasaResponse> Handle(CreateAfpTasaCommand request, CancellationToken cancellationToken)
        {
            var entidad = new AfpTasa
            {
                AfpCode = request.AfpCode.Trim(),
                ValidFrom = request.ValidFrom.Date,
                ValidTo = request.ValidTo?.Date,
                MandatoryContribution = request.MandatoryContribution,
                DisabilityInsurance = request.DisabilityInsurance,
                VariableCommission = request.VariableCommission,
                FixedCommission = request.FixedCommission,
                BalanceCommission = request.BalanceCommission,
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.AfpTasas.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.AfpTasas.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(AfpTasaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
