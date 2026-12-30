using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.SaveTareoTrabajador
{
    public record TareoDiaItem(
        DateTime Date,
        string? EntryMark,
        string? ExitMark,
        string? EarlyEntryAuthorized,
        int LateToleranceMinutes,
        int OvertimeDiscountMinutes,
        bool DiscountLunch,
        bool DiscountDinner,
        bool ForceScheduledExit,
        bool IsRestPermission,
        bool IsCompensated,
        string? MotivoDiaCode,
        string? RowVersion);

    /// <summary>Graba los días de una persona en la semana y recalcula sus horas.</summary>
    public record SaveTareoTrabajadorCommand(
        int Year,
        string WeekCode,
        string TrabajadorCode,
        List<TareoDiaItem> Dias
    ) : IRequest<Unit>;
}
