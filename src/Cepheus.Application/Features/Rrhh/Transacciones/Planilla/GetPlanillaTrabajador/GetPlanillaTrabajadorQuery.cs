using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.GetPlanillaTrabajador
{
    public record GetPlanillaTrabajadorQuery(int Year, string WeekCode, string TrabajadorCode)
        : IRequest<PlanillaDetalle>;

    public record PlanillaDetalle(
        string TrabajadorCode,
        string TrabajadorName,
        decimal SueldoBasico,
        decimal TotalIngresos,
        decimal TotalDescuentos,
        decimal TotalAportes,
        decimal Neto,
        IReadOnlyList<PlanillaDetalleLinea> Lineas);

    public record PlanillaDetalleLinea(string ConceptoCode, string ConceptoName, decimal Amount);
}
