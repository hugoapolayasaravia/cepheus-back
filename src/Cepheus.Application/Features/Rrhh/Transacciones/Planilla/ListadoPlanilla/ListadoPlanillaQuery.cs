using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.ListadoPlanilla
{
    public class ListadoPlanillaQuery : IRequest<ListadoPlanillaResult>
    {
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string? TipoTrabajadorCode { get; set; }
        public string? TrabajadorCode { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? SortBy { get; set; }      // trabajador | nombre | ingresos | neto
        public bool? SortDescending { get; set; }
    }

    public record ListadoPlanillaResult(
        PagedResult<PlanillaFila> Pagina,
        PlanillaTotales Totales,
        DateTime? CerradaEl,      // UTC; solo se informa al filtrar por tipo de trabajador
        string? CerradaPor,
        string? AsientoContable);

    public record PlanillaTotales(decimal Ingresos, decimal Descuentos, decimal Aportes, decimal Neto);

    public class PlanillaFila
    {
        public string TrabajadorCode { get; set; } = default!;
        public string TrabajadorName { get; set; } = default!;
        public decimal SueldoBasico { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal TotalDescuentos { get; set; }
        public decimal TotalAportes { get; set; }
        public decimal Neto { get; set; }
    }
}
