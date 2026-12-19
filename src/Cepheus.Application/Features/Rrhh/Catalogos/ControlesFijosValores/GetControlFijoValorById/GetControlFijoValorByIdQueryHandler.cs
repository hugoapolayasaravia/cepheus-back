using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.GetControlFijoValorById
{
    public class GetControlFijoValorByIdQueryHandler : IRequestHandler<GetControlFijoValorByIdQuery, ControlFijoValorResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetControlFijoValorByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ControlFijoValorResponse> Handle(GetControlFijoValorByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.ControlesFijosValores.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(ControlFijoValorProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Valor de control fijo {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
