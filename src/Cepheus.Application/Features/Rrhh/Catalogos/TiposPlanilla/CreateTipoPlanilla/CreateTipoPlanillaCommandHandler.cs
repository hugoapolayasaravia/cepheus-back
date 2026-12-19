using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.CreateTipoPlanilla
{
    public class CreateTipoPlanillaCommandHandler : IRequestHandler<CreateTipoPlanillaCommand, TipoPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateTipoPlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TipoPlanillaResponse> Handle(CreateTipoPlanillaCommand request, CancellationToken cancellationToken)
        {
            var entidad = new TipoPlanilla
            {
                Code = request.Code.Trim().ToUpper(),
                Name = request.Name.Trim(),
                HoursPerPeriod = request.HoursPerPeriod,
                DaysPerPeriod = request.DaysPerPeriod,
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.TiposPlanilla.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return Map(entidad);
        }

        internal static TipoPlanillaResponse Map(TipoPlanilla e) => new()
        {
            Code = e.Code,
            Name = e.Name,
            HoursPerPeriod = e.HoursPerPeriod,
            DaysPerPeriod = e.DaysPerPeriod,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            CreatedBy = e.CreatedBy,
            UpdatedBy = e.UpdatedBy,
            RowVersion = e.RowVersion
        };
    }
}
