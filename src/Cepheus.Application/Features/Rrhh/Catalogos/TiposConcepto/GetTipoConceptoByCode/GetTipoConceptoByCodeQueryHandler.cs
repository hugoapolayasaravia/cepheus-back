using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.GetTipoConceptoByCode
{
    public class GetTipoConceptoByCodeQueryHandler : IRequestHandler<GetTipoConceptoByCodeQuery, TipoConceptoResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetTipoConceptoByCodeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TipoConceptoResponse> Handle(GetTipoConceptoByCodeQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.TiposConcepto.Query()
                .AsNoTracking()
                .Where(t => t.Code == request.Code)
                .Select(t => new TipoConceptoResponse
                {
                    Code = t.Code,
                    Name = t.Name,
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
                throw new KeyNotFoundException($"Tipo de concepto {request.Code} no encontrado.");
            }

            return resultado;
        }
    }
}
