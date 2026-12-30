using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;

namespace Cepheus.Domain.Facturacion.Catalogos
{
    /// <summary>
    /// Cuadrante (zona de reparto) de una obra. Legacy: administracion.dbo.TZonaCuadrante
    /// (Codigo_Cua -> Code, Distrito_Cua -> District, Codigo_Ubi -> UbigeoCode, Referencia_Zon -> Reference).
    /// La distancia desde cada planta está en <see cref="CuadranteZonaPlanta"/> (TZonaCuadrantePlanta).
    /// </summary>
    public class CuadranteZona : IAuditableEntity
    {
        public string Code { get; set; } = default!;
        public string District { get; set; } = default!;
        public string? UbigeoCode { get; set; }
        public string Reference { get; set; } = default!;
        public bool IsActive { get; set; } = true;

        public ICollection<CuadranteZonaPlanta> Plantas { get; set; } = new List<CuadranteZonaPlanta>();

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }

    /// <summary>Distancia (km) del cuadrante a una planta. Legacy: TZonaCuadrantePlanta.</summary>
    public class CuadranteZonaPlanta
    {
        public string CuadranteCode { get; set; } = default!;
        public CuadranteZona Cuadrante { get; set; } = default!;

        public string PlantCode { get; set; } = default!;
        public Planta Planta { get; set; } = default!;

        public decimal DistanceKm { get; set; }
    }
}
