using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesHorometro.SaveUnidadesHorometroLote
{
    public class SaveUnidadesHorometroLoteCommandValidator : AbstractValidator<SaveUnidadesHorometroLoteCommand>
    {
        public const int MaxItems = 2000;
        private readonly IUnitOfWork _uow;

        public SaveUnidadesHorometroLoteCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Fecha).NotEmpty().WithMessage("La fecha es obligatoria.");

            RuleFor(x => x.Items)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("No hay horómetros para grabar.")
                .Must(i => i.Count <= MaxItems).WithMessage($"Demasiados registros en una sola grabación (máximo {MaxItems}).")
                .Must(i => i.Select(x => x.SubCentroCostoCode?.Trim().ToUpperInvariant()).Distinct().Count() == i.Count)
                    .WithMessage("Hay unidades repetidas en la grabación.");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.SubCentroCostoCode).NotEmpty().MaximumLength(6);
                item.RuleFor(i => i.Horometro)
                    .GreaterThanOrEqualTo(0).WithMessage("El horómetro no puede ser negativo.");
                item.RuleFor(i => i.Estado).IsInEnum().WithMessage("El estado del equipo no es válido.");
                item.RuleFor(i => i.PlantaAfectadaCode)
                    .NotEmpty().WithMessage("La planta afectada es obligatoria.")
                    .MaximumLength(2).WithMessage("El código de planta no puede exceder 2 caracteres.");
                item.RuleFor(i => i.EquipoCode).MaximumLength(8)
                    .WithMessage("El código de equipo no puede exceder 8 caracteres.");
            });

            // Existencia de unidades, plantas y equipos: una consulta por tipo (no una por fila).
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

                var equipos = items.Where(i => !string.IsNullOrWhiteSpace(i.EquipoCode))
                    .Select(i => i.EquipoCode!.Trim().ToUpperInvariant()).Distinct().ToList();
                if (equipos.Count > 0)
                {
                    var equiposOk = await _uow.Mantenimiento.Maestros.Equipos.Query()
                        .Where(e => equipos.Contains(e.Code)).Select(e => e.Code).ToListAsync(ct);
                    foreach (var code in equipos.Except(equiposOk))
                        context.AddFailure("Items", $"El equipo {code} no existe.");
                }
            });
        }
    }
}
