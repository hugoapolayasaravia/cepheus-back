using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.GetSubAreaByCode
{
    public class GetSubAreaByCodeQueryHandler : IRequestHandler<GetSubAreaByCodeQuery, SubAreaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetSubAreaByCodeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SubAreaResponse> Handle(GetSubAreaByCodeQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.SubAreas.Query()
                .AsNoTracking()
                .Where(t => t.Code == request.Code)
                .Select(SubAreaProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Subárea de trabajo {request.Code} no encontrado.");
            }

            return resultado;
        }
    }
}
