using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.ListadoHorariosSemana
{
    public class ListadoHorariosSemanaQuery : IRequest<ListadoHorariosSemanaResult>
    {
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string? TipoTrabajadorCode { get; set; }
        public string? SubAreaCode { get; set; }
        public string? Search { get; set; }
        public bool? SoloSinHorario { get; set; }
    }

    public class HorarioSemanaFila
    {
        public string TrabajadorCode { get; set; } = default!;
        public string TrabajadorName { get; set; } = default!;
        public string? TipoTrabajadorCode { get; set; }
        public string? TipoTrabajadorName { get; set; }
        public string? SubAreaCode { get; set; }
        public string? SubAreaName { get; set; }
        public string? CargoName { get; set; }
        public string? HorarioCode { get; set; }
        public string? HorarioName { get; set; }
    }

    public class ListadoHorariosSemanaResult
    {
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Total { get; set; }
        public int Asignados { get; set; }
        public bool Truncado { get; set; }
        public List<HorarioSemanaFila> Items { get; set; } = new();
    }
}
