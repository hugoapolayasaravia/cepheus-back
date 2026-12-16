using FluentValidation;

namespace Cepheus.Application.Features.Contabilidad.Reportes.DocumentosProveedores.GetReporteDocumentosProveedores;

public sealed class GetReporteDocumentosProveedoresQueryValidator : AbstractValidator<GetReporteDocumentosProveedoresQuery>
{
    public GetReporteDocumentosProveedoresQueryValidator()
    {
        RuleFor(x => x.FechaDesde).NotEmpty().WithMessage("La fecha inicial es obligatoria.");
        RuleFor(x => x.FechaHasta).NotEmpty().WithMessage("La fecha final es obligatoria.");
        RuleFor(x => x).Must(x => x.FechaDesde.Date <= x.FechaHasta.Date)
            .WithMessage("La fecha inicial debe ser menor o igual a la fecha final.");
        RuleFor(x => x.ProveedorCode).MaximumLength(5);
        RuleFor(x => x.Origen)
            .Must(o => string.IsNullOrWhiteSpace(o) || new[] { "T", "Z", "C", "L", "J" }.Contains(o.Trim().ToUpperInvariant()))
            .WithMessage("Origen debe ser C (Contabilidad), L (Logística), J (Caja chica) o T (Transportes).");
    }
}
