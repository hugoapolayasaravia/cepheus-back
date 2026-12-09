using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>
/// Filtro guardado que define qué artículos entran a una corrida. Legacy: dbo.pln_filtro.
/// Los campos Metodo/Abc/Familia/SubFamilia/Proveedor y sus exclusiones son listas separadas por coma
/// (o "TODOS" / null = sin restricción).
/// Los indicadores ConConsumo/ConStock/ConCompra/TodosActivos se conservan, pero el legacy ya no los aplica
/// (pln_sp_sincroniza_parametros eliminó todas las condiciones de movimiento); el motor tampoco.
/// </summary>
public class PlaniFiltro : IAuditableEntity
{
    public int Id { get; set; }
    public string Nombre { get; set; } = default!;
    public string PlantaCode { get; set; } = default!;
    public Planta Planta { get; set; } = default!;

    public string? Metodo { get; set; }
    public string? Abc { get; set; }
    public string? Familia { get; set; }
    public string? SubFamilia { get; set; }
    public string? Proveedor { get; set; }
    public string? FamiliaExcluir { get; set; }
    public string? SubFamiliaExcluir { get; set; }
    public string? ArticuloDesde { get; set; }
    public string? ArticuloHasta { get; set; }

    public bool ConConsumo { get; set; } = true;
    public bool ConStock { get; set; } = true;
    public bool ConCompra { get; set; } = true;
    public bool TodosActivos { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public byte[] RowVersion { get; set; } = default!;
}
