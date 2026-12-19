using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Feriados.CreateFeriado
{
    public class CreateFeriadoCommandHandler : IRequestHandler<CreateFeriadoCommand, FeriadoResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateFeriadoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<FeriadoResponse> Handle(CreateFeriadoCommand request, CancellationToken cancellationToken)
        {
            var entidad = new Feriado
            {
                Date = request.Date.Date,
                Name = string.IsNullOrWhiteSpace(request.Name) ? null : request.Name.Trim(),
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.Feriados.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.Feriados.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(FeriadoProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
