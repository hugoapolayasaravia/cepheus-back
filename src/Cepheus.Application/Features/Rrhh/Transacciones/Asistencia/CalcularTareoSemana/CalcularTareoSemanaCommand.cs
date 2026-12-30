using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.CalcularTareoSemana
{
    /// <summary>Vuelve a ajustar las marcas y calcular las horas de todos los que tienen asistencia en la semana.</summary>
    public record CalcularTareoSemanaCommand(int Year, string WeekCode) : IRequest<CalcularTareoSemanaResult>;

    public record CalcularTareoSemanaResult(int Calculados, int SinHorario);
}
