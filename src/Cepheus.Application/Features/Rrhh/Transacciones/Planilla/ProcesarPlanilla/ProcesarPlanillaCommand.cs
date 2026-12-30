using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.ProcesarPlanilla
{
    public record ProcesarPlanillaCommand(int Year, string WeekCode, string TipoTrabajadorCode)
        : IRequest<ProcesarPlanillaResult>;

    public record ProcesarPlanillaResult(
        int Procesados,
        IReadOnlyList<string> SinSueldo,
        decimal TotalIngresos,
        decimal TotalDescuentos,
        decimal TotalAportes);
}
