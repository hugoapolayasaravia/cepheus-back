using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.CreateSubArea
{
    public class CreateSubAreaCommandHandler : IRequestHandler<CreateSubAreaCommand, SubAreaResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateSubAreaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SubAreaResponse> Handle(CreateSubAreaCommand request, CancellationToken cancellationToken)
        {
            var entidad = new SubArea
            {
                Code = request.Code.Trim(),
                Name = request.Name.Trim(),
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.SubAreas.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.SubAreas.Query()
                .AsNoTracking()
                .Where(t => t.Code == entidad.Code)
                .Select(SubAreaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
