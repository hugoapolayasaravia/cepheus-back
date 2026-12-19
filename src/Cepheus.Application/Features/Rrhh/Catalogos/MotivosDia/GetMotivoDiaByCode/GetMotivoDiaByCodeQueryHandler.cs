using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.GetMotivoDiaByCode
{
    public class GetMotivoDiaByCodeQueryHandler : IRequestHandler<GetMotivoDiaByCodeQuery, MotivoDiaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetMotivoDiaByCodeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<MotivoDiaResponse> Handle(GetMotivoDiaByCodeQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.MotivosDia.Query()
                .AsNoTracking()
                .Where(t => t.Code == request.Code)
                .Select(t => new MotivoDiaResponse
                {
                    Code = t.Code,
                    Name = t.Name,
                    Abbreviation = t.Abbreviation,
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
                throw new KeyNotFoundException($"Motivo de día {request.Code} no encontrado.");
            }

            return resultado;
        }
    }
}
