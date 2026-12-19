using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.CreateTopeHorasOrdinarias
{
    public class CreateTopeHorasOrdinariasCommandHandler : IRequestHandler<CreateTopeHorasOrdinariasCommand, TopeHorasOrdinariasResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateTopeHorasOrdinariasCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TopeHorasOrdinariasResponse> Handle(CreateTopeHorasOrdinariasCommand request, CancellationToken cancellationToken)
        {
            var entidad = new TopeHorasOrdinarias
            {
                Code = request.Code.Trim().ToUpper(),
                Name = request.Name.Trim(),
                Hours = request.Hours,
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.TopesHorasOrdinarias.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return Map(entidad);
        }

        internal static TopeHorasOrdinariasResponse Map(TopeHorasOrdinarias e) => new()
        {
            Code = e.Code,
            Name = e.Name,
            Hours = e.Hours,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            CreatedBy = e.CreatedBy,
            UpdatedBy = e.UpdatedBy,
            RowVersion = e.RowVersion
        };
    }
}
