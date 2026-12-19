using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.CreateTipoConcepto
{
    public class CreateTipoConceptoCommandHandler : IRequestHandler<CreateTipoConceptoCommand, TipoConceptoResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateTipoConceptoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TipoConceptoResponse> Handle(CreateTipoConceptoCommand request, CancellationToken cancellationToken)
        {
            var entidad = new TipoConcepto
            {
                Code = request.Code.Trim().ToUpper(),
                Name = request.Name.Trim(),
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.TiposConcepto.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return Map(entidad);
        }

        internal static TipoConceptoResponse Map(TipoConcepto e) => new()
        {
            Code = e.Code,
            Name = e.Name,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            CreatedBy = e.CreatedBy,
            UpdatedBy = e.UpdatedBy,
            RowVersion = e.RowVersion
        };
    }
}
