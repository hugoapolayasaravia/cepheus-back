using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.GetSubAreaHoraAl40ById
{
    public class GetSubAreaHoraAl40ByIdQueryHandler : IRequestHandler<GetSubAreaHoraAl40ByIdQuery, SubAreaHoraAl40Response>
    {
        private readonly IUnitOfWork _uow;

        public GetSubAreaHoraAl40ByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SubAreaHoraAl40Response> Handle(GetSubAreaHoraAl40ByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.SubAreasHorasAl40.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(SubAreaHoraAl40Projection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Regla de horas al 40 % {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
