using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.GetSubAreaRefrigerioById
{
    public class GetSubAreaRefrigerioByIdQueryHandler : IRequestHandler<GetSubAreaRefrigerioByIdQuery, SubAreaRefrigerioResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetSubAreaRefrigerioByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SubAreaRefrigerioResponse> Handle(GetSubAreaRefrigerioByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.SubAreasRefrigerios.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(SubAreaRefrigerioProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Refrigerio por subárea {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
