using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesParada.SaveUnidadesParadaLote
{
    public class SaveUnidadesParadaLoteCommandValidator : AbstractValidator<SaveUnidadesParadaLoteCommand>
    {
        public const int MaxItems = 2000;
        private readonly IUnitOfWork _uow;

        public SaveUnidadesParadaLoteCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Fecha).NotEmpty().WithMessage("La fecha es obligatoria.");

            RuleFor(x => x.Items)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("No hay paradas para grabar.")
                .Must(i => i.Count <= MaxItems).WithMessage($"Demasiados registros en una sola grabación (máximo {MaxItems}).")
                .Must(i => i.Select(x => x.SubCentroCostoCode?.Trim().ToUpperInvariant()).Distinct().Count() == i.Count)
                    .WithMessage("Hay unidades repetidas en la grabación.");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.SubCentroCostoCode).NotEmpty().MaximumLength(6);
                item.RuleFor(i => i.Horas)
                    .GreaterThanOrEqualTo(0).WithMessage("Las horas de parada no pueden ser negativas.")
                    .LessThanOrEqualTo(12).WithMessage("Las horas de parada no pueden ser mayores a 12 por día.");
                item.RuleFor(i => i.Estado).IsInEnum().WithMessage("La causa de falla (estado del equipo) no es válida.");
                item.RuleFor(i => i.PlantaAfectadaCode)
                    .NotEmpty().WithMessage("La planta afectada es obligatoria.")
                    .MaximumLength(2).WithMessage("El código de planta no puede exceder 2 caracteres.");
                item.RuleFor(i => i.FallaCode).MaximumLength(5)
                    .WithMessage("El código de falla no puede exceder 5 caracteres.");
            });

            // Existencia de unidades, plantas y fallas: una consulta por tipo (no una por fila).
            RuleFor(x => x.Items).CustomAsync(async (items, context, ct) =>
            {
                if (items is null || items.Count == 0 || items.Count > MaxItems) return;

                var unidades = items.Select(i => (i.SubCentroCostoCode ?? "").Trim().ToUpperInvariant()).Distinct().ToList();
                var validas = await _uow.Logistica.Maestros.SubCentrosCosto.Query()
                    .Where(s => s.IsUnit && unidades.Contains(s.Code))
                    .Select(s => s.Code)
                    .ToListAsync(ct);
                foreach (var code in unidades.Except(validas))
                    context.AddFailure("Items", $"{code} no existe o no está marcado como unidad.");

                var plantas = items.Select(i => (i.PlantaAfectadaCode ?? "").Trim().ToUpperInvariant()).Distinct().ToList();
                var plantasOk = await _uow.Comunes.Plantas.Query()
                    .Where(p => plantas.Contains(p.Code)).Select(p => p.Code).ToListAsync(ct);
                foreach (var code in plantas.Except(plantasOk))
                    context.AddFailure("Items", $"La planta afectada {code} no existe.");

                var fallas = items.Where(i => !string.IsNullOrWhiteSpace(i.FallaCode))
                    .Select(i => i.FallaCode!.Trim().ToUpperInvariant()).Distinct().ToList();
                if (fallas.Count > 0)
                {
                    var fallasOk = await _uow.Mantenimiento.Catalogos.Fallas.Query()
                        .Where(f => fallas.Contains(f.Code)).Select(f => f.Code).ToListAsync(ct);
                    foreach (var code in fallas.Except(fallasOk))
                        context.AddFailure("Items", $"La falla {code} no existe.");
                }
            });
        }
    }
}
