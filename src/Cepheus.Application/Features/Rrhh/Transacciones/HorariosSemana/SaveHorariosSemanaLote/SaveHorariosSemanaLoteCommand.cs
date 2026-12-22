using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.SaveHorariosSemanaLote
{
    /// <summary>Una fila: el horario de un trabajador en la semana. HorarioCode vacío = quitar la asignación.</summary>
    public record HorarioSemanaItem(string TrabajadorCode, string? HorarioCode);

    public record SaveHorariosSemanaLoteCommand(
        int Year,
        string WeekCode,
        List<HorarioSemanaItem> Items
    ) : IRequest<SaveHorariosSemanaLoteResult>;

    public record SaveHorariosSemanaLoteResult(int Insertados, int Actualizados, int Eliminados);
}
