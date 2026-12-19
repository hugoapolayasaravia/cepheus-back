using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.GetHorarioDiaById
{
    public class GetHorarioDiaByIdQueryHandler : IRequestHandler<GetHorarioDiaByIdQuery, HorarioDiaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetHorarioDiaByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<HorarioDiaResponse> Handle(GetHorarioDiaByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.HorariosDias.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(HorarioDiaProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Día de horario {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
