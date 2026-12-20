using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.CreateHorarioSubArea
{
    public class CreateHorarioSubAreaCommandHandler : IRequestHandler<CreateHorarioSubAreaCommand, HorarioSubAreaResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateHorarioSubAreaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<HorarioSubAreaResponse> Handle(CreateHorarioSubAreaCommand request, CancellationToken cancellationToken)
        {
            var entidad = new HorarioSubArea
            {
                SubAreaCode = request.SubAreaCode.Trim(),
                HorarioCode = request.HorarioCode.Trim(),
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.HorariosSubAreas.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.HorariosSubAreas.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(HorarioSubAreaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
