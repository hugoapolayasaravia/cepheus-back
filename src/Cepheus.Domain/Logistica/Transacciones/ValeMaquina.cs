using Cepheus.Domain.Comun;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Mantenimiento.Catalogos;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>
/// Máquina o herramienta prestada en un Vale de Salida (pestaña «Máquinas y/o herramientas» del vale).
///
/// Legacy: dbo.MValesDetMaq. PK legacy y de esta entidad: (Codigo_Pla, Codigo_Val, Codigo_Maq).
///   Codigo_Maq -> MaquinaCode (catálogo Mantenimiento.Maquina)
///   Fecha_Pro  -> FechaProceso (fecha del retiro)
///   Cantidad   -> Cantidad
///   Hora       -> Hora (HH:mm del retiro)
///   Codigo_Est -> Estado (25 = Retirada, 14 = Devuelta)
/// </summary>
public class ValeMaquina : IAuditableEntity
{
    public string PlantaCode { get; set; } = default!;
    public string ValeCode { get; set; } = default!;
    public Vale Vale { get; set; } = default!;

    public string MaquinaCode { get; set; } = default!;
    public Maquina Maquina { get; set; } = default!;

    public DateTime FechaProceso { get; set; }
    public decimal Cantidad { get; set; }
    public string Hora { get; set; } = "00:00";

    public EstadoValeMaquina Estado { get; set; } = EstadoValeMaquina.Retirada;

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
