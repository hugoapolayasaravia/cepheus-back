using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.GetHorarioSubAreaById
{
    public class GetHorarioSubAreaByIdQueryHandler : IRequestHandler<GetHorarioSubAreaByIdQuery, HorarioSubAreaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetHorarioSubAreaByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<HorarioSubAreaResponse> Handle(GetHorarioSubAreaByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.HorariosSubAreas.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(HorarioSubAreaProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Horario permitido por subárea {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
