using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.UpdateFormulaPlanilla
{
    public class UpdateFormulaPlanillaCommandHandler : IRequestHandler<UpdateFormulaPlanillaCommand, FormulaPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateFormulaPlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<FormulaPlanillaResponse> Handle(UpdateFormulaPlanillaCommand request, CancellationToken cancellationToken)
        {
            var llave = request.Code.Trim().ToUpper();
            var current = await _uow.Rrhh.Catalogos.FormulasPlanilla.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code == llave, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Fórmula de planilla {llave} no encontrado.");
            }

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
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.FormulasPlanilla.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.FormulasPlanilla.Query()
                .AsNoTracking()
                .Where(t => t.Code == entidad.Code)
                .Select(FormulaPlanillaProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
