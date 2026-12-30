using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.GetBoletas
{
    /// <summary>Boletas de una semana procesada; con TrabajadorCode, solo la de esa persona.</summary>
    public class GetBoletasQuery : IRequest<BoletasResult>
    {
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string TipoTrabajadorCode { get; set; } = default!;
        public string? TrabajadorCode { get; set; }
    }

    public record BoletasResult(
        string Ruc,
        string RegistroPatronal,
        string WeekCode,
        DateTime StartDate,
        DateTime EndDate,
        IReadOnlyList<Boleta> Boletas,
        bool Mensual);

    public record Boleta(
        string TrabajadorCode,
        string Nombre,
        string? Documento,
        string? SubArea,
        string? Ocupacion,
        DateTime? FechaIngreso,
        string? Afp,                 // null = ONP
        string? Cuspp,
        decimal JornalBasico,
        decimal HorasOrdinarias,
        decimal Horas25,
        decimal Horas35,
        decimal Horas40,
        decimal HorasDescanso,
        IReadOnlyList<BoletaLinea> Lineas,
        decimal TotalIngresos,
        decimal TotalDescuentos,
        decimal TotalAportes,
        decimal Neto);

    public record BoletaLinea(string ConceptoCode, string Nombre, decimal Amount);
}
