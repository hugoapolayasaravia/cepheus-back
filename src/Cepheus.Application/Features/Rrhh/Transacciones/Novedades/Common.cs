using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Novedades
{
    internal static class NovedadRules
    {
        /// <summary>Variables de fórmula que se ingresan cada semana (las demás salen de la ficha o del tareo).</summary>
        public static readonly IReadOnlyDictionary<string, string> Variables = new Dictionary<string, string>
        {
            ["CMD"] = "Consumo de comedor (importe)",
            ["CAF"] = "Consumo de cafetería (importe)",
            ["VAC"] = "Vacaciones (importe a pagar)",
            ["T5T"] = "Retención de 5ta categoría (importe)",
            ["GTF"] = "Gratificación (importe a pagar)",
            ["DME"] = "Descanso médico (importe)",
            ["SBO"] = "Subsidio (importe)",
            ["BDQ"] = "Bonificación por campaña (1 = le corresponde)",
            ["MOV"] = "Movilidad (número de días)",
            ["E25"] = "Horas extras al 25 % (mensual)",
            ["E35"] = "Horas extras al 35 % (mensual)",
            ["ED0"] = "Horas al 100 % (mensual)",
            ["ED1"] = "Horas extras convenio 25 % (mensual)",
            ["ED2"] = "Horas extras convenio 35 % (mensual)",
        };

        /// <summary>Tipo de trabajador vigente de una persona (null si no tiene datos laborales).</summary>
        public static Task<string?> TipoAsync(IUnitOfWork uow, string trabajadorCode, CancellationToken ct)
            => uow.Rrhh.Maestros.TrabajadorLaborals.Query().AsNoTracking()
                .Where(l => l.IsActive && l.TrabajadorCode == trabajadorCode)
                .OrderByDescending(l => l.Id)
                .Select(l => l.TipoTrabajadorCode)
                .FirstOrDefaultAsync(ct);

        /// <summary>No se toca lo de una semana cerrada para el tipo de la persona.</summary>
        public static async Task ExigirSemanaAbiertaAsync(
            IUnitOfWork uow, int year, string week, string trabajadorCode, CancellationToken ct)
        {
            var tipo = await TipoAsync(uow, trabajadorCode, ct);

            if (tipo is not null && await uow.Rrhh.Transacciones.PlanillaCierres.Query()
                    .AnyAsync(c => c.Year == year && c.WeekCode == week && c.TipoTrabajadorCode == tipo, ct))
                throw new InvalidOperationException("El periodo está cerrado para este tipo de trabajador.");
        }
    }
}
