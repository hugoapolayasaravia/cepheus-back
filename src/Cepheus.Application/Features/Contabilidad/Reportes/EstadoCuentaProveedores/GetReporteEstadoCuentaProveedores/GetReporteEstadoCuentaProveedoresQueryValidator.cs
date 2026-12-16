using FluentValidation;

namespace Cepheus.Application.Features.Contabilidad.Reportes.EstadoCuentaProveedores.GetReporteEstadoCuentaProveedores;

public sealed class GetReporteEstadoCuentaProveedoresQueryValidator : AbstractValidator<GetReporteEstadoCuentaProveedoresQuery>
{
    public GetReporteEstadoCuentaProveedoresQueryValidator()
    {
        RuleFor(x => x.FechaCorte).NotEmpty().WithMessage("La fecha de corte es obligatoria.");
        RuleFor(x => x.PlantaCode).MaximumLength(2);
        RuleFor(x => x.ProveedorCode).MaximumLength(5);
    }
}
