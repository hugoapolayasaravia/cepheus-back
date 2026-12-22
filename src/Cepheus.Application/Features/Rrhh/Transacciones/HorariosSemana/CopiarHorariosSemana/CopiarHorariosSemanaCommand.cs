using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.CopiarHorariosSemana
{
    /// <summary>Copia los horarios de una semana a otra, para el personal vigente en la semana de destino.</summary>
    public record CopiarHorariosSemanaCommand(
        int FromYear,
        string FromWeekCode,
        int ToYear,
        string ToWeekCode,
        string? TipoTrabajadorCode,
        string? SubAreaCode,
        bool Sobrescribir
    ) : IRequest<CopiarHorariosSemanaResult>;

    public record CopiarHorariosSemanaResult(int Copiados, int YaAsignados, int NoPermitidos, int SinPersonalVigente);
}
