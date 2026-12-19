using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.GetTopeHorasOrdinariasByCode
{
    public class GetTopeHorasOrdinariasByCodeQueryHandler : IRequestHandler<GetTopeHorasOrdinariasByCodeQuery, TopeHorasOrdinariasResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetTopeHorasOrdinariasByCodeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TopeHorasOrdinariasResponse> Handle(GetTopeHorasOrdinariasByCodeQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.TopesHorasOrdinarias.Query()
                .AsNoTracking()
                .Where(t => t.Code == request.Code)
                .Select(t => new TopeHorasOrdinariasResponse
                {
                    Code = t.Code,
                    Name = t.Name,
                    Hours = t.Hours,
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
                throw new KeyNotFoundException($"Tope de horas ordinarias {request.Code} no encontrado.");
            }

            return resultado;
        }
    }
}
