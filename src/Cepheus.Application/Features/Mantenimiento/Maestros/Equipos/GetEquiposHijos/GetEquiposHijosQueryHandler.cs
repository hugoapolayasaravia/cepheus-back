using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Maestros.Equipos.GetEquiposHijos
{
    public class GetEquiposHijosQueryHandler : IRequestHandler<GetEquiposHijosQuery, List<EquipoNodoResponse>>
    {
        /// <summary>Largo del código del padre que corresponde a cada nivel (1 → 2 → 4 → 6 → 8).</summary>
        private static readonly Dictionary<int, int> LargoPadreEsperado = new() { [2] = 1, [4] = 2, [6] = 4, [8] = 6 };

        private readonly IUnitOfWork _uow;

        public GetEquiposHijosQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<EquipoNodoResponse>> Handle(GetEquiposHijosQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Mantenimiento.Maestros.Equipos.Query().AsNoTracking();
            if (request.IsActive.HasValue)
            {
                var activo = request.IsActive.Value;
                query = query.Where(e => e.IsActive == activo);
            }

            // Solo código, nombre, nivel y subcentro (6 000 filas cortas): el árbol se arma en memoria en cada pedido, sin traer
            // el maestro completo al navegador.
            var filas = (await query
                    .Select(e => new { e.Code, e.Name, e.Nivel, e.SubCentroCostoCode, e.IsActive })
                    .ToListAsync(cancellationToken))
                .Select(e => new
                {
                    Code = e.Code.Trim().ToUpperInvariant(),
                    Name = (e.Name ?? string.Empty).Trim(),
                    e.Nivel,
                    Sub = string.IsNullOrWhiteSpace(e.SubCentroCostoCode) ? null : e.SubCentroCostoCode.Trim(),
                    e.IsActive
                })
                .ToList();

            var existentes = new HashSet<string>(filas.Select(f => f.Code));

            string? PadreDe(string code)
            {
                for (var len = code.Length - 1; len >= 1; len--)
                {
                    var prefijo = code[..len];
                    if (existentes.Contains(prefijo)) return prefijo;
                }
                return null;
            }

            var conPadre = filas.Select(f => (Fila: f, Padre: PadreDe(f.Code))).ToList();
            var hijosPorPadre = conPadre.ToLookup(x => x.Padre ?? string.Empty, x => x.Fila);

            var padre = (request.Padre ?? string.Empty).Trim().ToUpperInvariant();

            return conPadre
                .Where(x => (x.Padre ?? string.Empty) == padre)
                .OrderBy(x => x.Fila.Code, StringComparer.Ordinal)
                .Select(x =>
                {
                    var f = x.Fila;
                    var fuera = LargoPadreEsperado.TryGetValue(f.Nivel, out var largo)
                                && (x.Padre?.Length ?? 0) != largo;
                    return new EquipoNodoResponse
                    {
                        Code = f.Code,
                        Name = f.Name,
                        Nivel = f.Nivel,
                        SubCentroCostoCode = f.Sub,
                        IsActive = f.IsActive,
                        HijosCount = hijosPorPadre[f.Code].Count(),
                        FueraDeRama = fuera,
                        PadreEsperado = fuera && f.Code.Length >= largo ? f.Code[..largo] : null
                    };
                })
                .ToList();
        }
    }
}
