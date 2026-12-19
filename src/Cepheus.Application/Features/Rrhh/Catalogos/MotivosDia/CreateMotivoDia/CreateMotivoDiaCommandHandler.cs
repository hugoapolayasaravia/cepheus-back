using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.CreateMotivoDia
{
    public class CreateMotivoDiaCommandHandler : IRequestHandler<CreateMotivoDiaCommand, MotivoDiaResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateMotivoDiaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<MotivoDiaResponse> Handle(CreateMotivoDiaCommand request, CancellationToken cancellationToken)
        {
            var entidad = new MotivoDia
            {
                Code = request.Code.Trim().ToUpper(),
                Name = request.Name.Trim(),
                Abbreviation = request.Abbreviation.Trim(),
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.MotivosDia.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return Map(entidad);
        }

        internal static MotivoDiaResponse Map(MotivoDia e) => new()
        {
            Code = e.Code,
            Name = e.Name,
            Abbreviation = e.Abbreviation,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            CreatedBy = e.CreatedBy,
            UpdatedBy = e.UpdatedBy,
            RowVersion = e.RowVersion
        };
    }
}
