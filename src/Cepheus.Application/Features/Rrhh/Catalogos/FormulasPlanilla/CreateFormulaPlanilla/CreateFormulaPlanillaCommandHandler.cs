using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.CreateFormulaPlanilla
{
    public class CreateFormulaPlanillaCommandHandler : IRequestHandler<CreateFormulaPlanillaCommand, FormulaPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateFormulaPlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<FormulaPlanillaResponse> Handle(CreateFormulaPlanillaCommand request, CancellationToken cancellationToken)
        {
            var entidad = new FormulaPlanilla
            {
                Code = request.Code.Trim().ToUpper(),
                FormulaType = request.FormulaType.Trim(),
                TipoTrabajadorCode = request.TipoTrabajadorCode.Trim(),
                Name = request.Name.Trim(),
                Expression = request.Expression.Trim(),
                PeriodsValue = request.PeriodsValue,
                AccountCode = string.IsNullOrWhiteSpace(request.AccountCode) ? null : request.AccountCode.Trim(),
                AnnexCode = string.IsNullOrWhiteSpace(request.AnnexCode) ? null : request.AnnexCode.Trim(),
                IsActive = true
            };

            await _uow.Rrhh.Catalogos.FormulasPlanilla.AddAsync(entidad, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Rrhh.Catalogos.FormulasPlanilla.Query()
                .AsNoTracking()
                .Where(t => t.Code == entidad.Code)
                .Select(FormulaPlanillaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
