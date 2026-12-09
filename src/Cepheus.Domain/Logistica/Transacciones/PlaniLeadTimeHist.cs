using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>
/// Tiempo de entrega observado de una compra: días entre la fecha de emisión de la orden de compra y su última recepción procesada.
/// Legacy: dbo.pln_lead_time_hist, reconstruida por planta en cada corrida.
/// </summary>
public class PlaniLeadTimeHist : IAuditableEntity
{
    public long Id { get; set; }
    public string PlantaCode { get; set; } = default!;
    public string ArticuloCode { get; set; } = default!;
    public Articulo Articulo { get; set; } = default!;
    public string OrdenCompraCode { get; set; } = default!;
    public DateTime FechaCompra { get; set; }
    public DateTime? FechaPrimeraRecepcion { get; set; }
    public DateTime? FechaUltimaRecepcion { get; set; }
    public decimal? CantidadComprada { get; set; }
    public decimal? CantidadRecibida { get; set; }
    public int? DiasLeadTime { get; set; }
    public bool EntregaParcial { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

}
