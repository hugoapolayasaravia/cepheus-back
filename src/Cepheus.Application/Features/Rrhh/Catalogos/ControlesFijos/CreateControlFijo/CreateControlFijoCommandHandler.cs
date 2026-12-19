using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.CreateControlFijo
{
    public class CreateControlFijoCommandHandler : IRequestHandler<CreateControlFijoCommand, ControlFijoResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateControlFijoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ControlFijoResponse> Handle(CreateControlFijoCommand request, CancellationToken cancellationToken)
        {
            var entidad = new ControlFijo
            {
                Code = request.Code.Trim().ToUpper(),
                Name = request.Name.Trim(),
                CalculationType = request.CalculationType.Trim().ToUpper(),
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.ControlesFijos.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return Map(entidad);
        }

        internal static ControlFijoResponse Map(ControlFijo e) => new()
        {
            Code = e.Code,
            Name = e.Name,
            CalculationType = e.CalculationType,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            CreatedBy = e.CreatedBy,
            UpdatedBy = e.UpdatedBy,
            RowVersion = e.RowVersion
        };
    }
}
