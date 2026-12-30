using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.ListadoTareo
{
    public class ListadoTareoQuery : IRequest<PagedResult<TareoFila>>
    {
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string? TipoTrabajadorCode { get; set; }
        public string? SubAreaCode { get; set; }
        public string? TrabajadorCode { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? SortBy { get; set; }      // trabajador | nombre | horario
        public bool? SortDescending { get; set; }
    }

    public class TareoFila
    {
        public string TrabajadorCode { get; set; } = default!;
        public string TrabajadorName { get; set; } = default!;
        public string? SubAreaName { get; set; }
        public string? HorarioCode { get; set; }
        public string? HorarioName { get; set; }
        public bool Calculado { get; set; }
        public int? DaysWorked { get; set; }
        public decimal? OrdinaryHours { get; set; }
        public decimal? Overtime25Hours { get; set; }
        public decimal? Overtime35Hours { get; set; }
        public decimal? Overtime40Hours { get; set; }
        public decimal? RestHolidayHours { get; set; }
    }
}
