using Cepheus.Domain.Rrhh.Transacciones;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common
{
    /// <summary>Datos de la ficha y del tareo de una persona que intervienen en el cálculo.</summary>
    internal sealed record PersonaPlanilla(
        string TrabajadorCode,
        decimal SueldoBasico,
        int Hijos,
        string? AfpCode,
        string? SctrCode,
        bool EssaludVida,
        bool Sindicalizado,
        bool HorarioNocturno,
        HorasSemanaTrabajador? Horas);
}
