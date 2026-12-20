using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.CreateSubAreaRefrigerio
{
    public class CreateSubAreaRefrigerioCommandHandler : IRequestHandler<CreateSubAreaRefrigerioCommand, SubAreaRefrigerioResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateSubAreaRefrigerioCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SubAreaRefrigerioResponse> Handle(CreateSubAreaRefrigerioCommand request, CancellationToken cancellationToken)
        {
            var entidad = new SubAreaRefrigerio
            {
                SubAreaCode = request.SubAreaCode.Trim(),
                TipoTrabajadorCode = request.TipoTrabajadorCode.Trim(),
                HasLunch = request.HasLunch,
                LunchMinutes = request.LunchMinutes,
                HasDinner = request.HasDinner,
                DinnerMinutes = request.DinnerMinutes,
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.SubAreasRefrigerios.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.SubAreasRefrigerios.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(SubAreaRefrigerioProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
