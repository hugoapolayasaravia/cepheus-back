using MediatR;

namespace Cepheus.Application.Features.Mantenimiento.Maestros.Equipos.GetEquiposHijos
{
    /// <summary>
    /// Hijos directos de un equipo para el árbol de búsqueda. La jerarquía la define el código: el padre de un equipo es
    /// el equipo de código más largo que sea prefijo suyo (F1BE01 → F1BE → F1 → F), igual que el maestro de equipos.
    /// Sin <see cref="Padre"/> devuelve las raíces (equipos sin ningún prefijo existente).
    /// </summary>
    public class GetEquiposHijosQuery : IRequest<List<EquipoNodoResponse>>
    {
        public string? Padre { get; set; }
        public bool? IsActive { get; set; }
    }
}
