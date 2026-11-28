namespace Cepheus.Application.Features.Mantenimiento.Maestros.Equipos.GetEquiposHijos
{
    /// <summary>Un equipo en el árbol: con cuántos hijos directos tiene, para poder desplegarlo sin traer todo el maestro.</summary>
    public class EquipoNodoResponse
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public int Nivel { get; set; }
        public string? SubCentroCostoCode { get; set; }
        public bool IsActive { get; set; }
        public int HijosCount { get; set; }

        /// <summary>
        /// El código no sigue la jerarquía de niveles (1 → 2 → 4 → 6 → 8): su padre por prefijo no es el del nivel anterior.
        /// Suele ser un error de digitación (p. ej. «FIBM14» con la letra I en vez de «F1BM14»).
        /// </summary>
        public bool FueraDeRama { get; set; }

        /// <summary>Código del padre que le correspondería por su nivel (solo si <see cref="FueraDeRama"/>).</summary>
        public string? PadreEsperado { get; set; }
    }
}
