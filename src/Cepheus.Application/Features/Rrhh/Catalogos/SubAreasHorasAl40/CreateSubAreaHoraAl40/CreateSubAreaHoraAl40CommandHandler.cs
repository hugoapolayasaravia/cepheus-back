using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.CreateSubAreaHoraAl40
{
    public class CreateSubAreaHoraAl40CommandHandler : IRequestHandler<CreateSubAreaHoraAl40Command, SubAreaHoraAl40Response>
    {
        private readonly IUnitOfWork _uow;

        public CreateSubAreaHoraAl40CommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SubAreaHoraAl40Response> Handle(CreateSubAreaHoraAl40Command request, CancellationToken cancellationToken)
        {
            var entidad = new SubAreaHoraAl40
            {
                SubAreaCode = request.SubAreaCode.Trim(),
                StartTime = request.StartTime.Trim(),
                EndTime = string.IsNullOrWhiteSpace(request.EndTime) ? null : request.EndTime.Trim(),
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.SubAreasHorasAl40.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.SubAreasHorasAl40.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(SubAreaHoraAl40Projection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
