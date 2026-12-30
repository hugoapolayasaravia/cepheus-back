using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.CerrarPlanilla
{
    /// <summary>Cerrada = true cierra la semana; false la reabre.</summary>
    public record CerrarPlanillaCommand(int Year, string WeekCode, string TipoTrabajadorCode, bool Cerrada)
        : IRequest<Unit>;
}
