using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.GetTipoPlanillaByCode
{
    public class GetTipoPlanillaByCodeQueryHandler : IRequestHandler<GetTipoPlanillaByCodeQuery, TipoPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetTipoPlanillaByCodeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TipoPlanillaResponse> Handle(GetTipoPlanillaByCodeQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.TiposPlanilla.Query()
                .AsNoTracking()
                .Where(t => t.Code == request.Code)
                .Select(t => new TipoPlanillaResponse
                {
                    Code = t.Code,
                    Name = t.Name,
                    HoursPerPeriod = t.HoursPerPeriod,
                    DaysPerPeriod = t.DaysPerPeriod,
                    IsActive = t.IsActive,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    CreatedBy = t.CreatedBy,
                    UpdatedBy = t.UpdatedBy,
                    RowVersion = t.RowVersion
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Tipo de planilla {request.Code} no encontrado.");
            }

            return resultado;
        }
    }
}
