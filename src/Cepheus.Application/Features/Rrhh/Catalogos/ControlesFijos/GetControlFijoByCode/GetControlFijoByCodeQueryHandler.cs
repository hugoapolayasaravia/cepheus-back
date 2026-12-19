using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.GetControlFijoByCode
{
    public class GetControlFijoByCodeQueryHandler : IRequestHandler<GetControlFijoByCodeQuery, ControlFijoResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetControlFijoByCodeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ControlFijoResponse> Handle(GetControlFijoByCodeQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.ControlesFijos.Query()
                .AsNoTracking()
                .Where(t => t.Code == request.Code)
                .Select(t => new ControlFijoResponse
                {
                    Code = t.Code,
                    Name = t.Name,
                    CalculationType = t.CalculationType,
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
                throw new KeyNotFoundException($"Control fijo {request.Code} no encontrado.");
            }

            return resultado;
        }
    }
}
