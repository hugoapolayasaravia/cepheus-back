using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Feriados.GetFeriadoById
{
    public class GetFeriadoByIdQueryHandler : IRequestHandler<GetFeriadoByIdQuery, FeriadoResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetFeriadoByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<FeriadoResponse> Handle(GetFeriadoByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.Feriados.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(FeriadoProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Feriado {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
