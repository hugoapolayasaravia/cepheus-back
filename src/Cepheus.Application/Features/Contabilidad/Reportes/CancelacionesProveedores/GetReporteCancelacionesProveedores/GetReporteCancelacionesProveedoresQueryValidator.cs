using Cepheus.Application.Features.Contabilidad.Reportes.Common;
using FluentValidation;

namespace Cepheus.Application.Features.Contabilidad.Reportes.CancelacionesProveedores.GetReporteCancelacionesProveedores;

public sealed class GetReporteCancelacionesProveedoresQueryValidator : AbstractValidator<GetReporteCancelacionesProveedoresQuery>
{
    public GetReporteCancelacionesProveedoresQueryValidator()
    {
        // Con la operación indicada no se piden fechas; sin ella, el rango es obligatorio.
        When(x => ReporteContabilidadRules.Operacion(x.Operacion) is null, () =>
        {
            RuleFor(x => x.FechaDesde).NotNull().WithMessage("La fecha inicial es obligatoria.");
            RuleFor(x => x.FechaHasta).NotNull().WithMessage("La fecha final es obligatoria.");
            RuleFor(x => x).Must(x => !x.FechaDesde.HasValue || !x.FechaHasta.HasValue || x.FechaDesde.Value.Date <= x.FechaHasta.Value.Date)
                .WithMessage("FechaDesde no puede ser mayor a FechaHasta.");
        });

        RuleFor(x => x.Ruc).MaximumLength(11);
        RuleFor(x => x.BancoCode).MaximumLength(3);
        RuleFor(x => x.NumeroCheque).MaximumLength(20);
        RuleFor(x => x.NumeroComprobanteRetencion).MaximumLength(10);
        RuleFor(x => x.Operacion).MaximumLength(10);
    }
}
