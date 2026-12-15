using Cepheus.Domain.Comun;
using Cepheus.Domain.Mantenimiento.Catalogos;

namespace Cepheus.Domain.Mantenimiento.Maestros
{
    /// <summary>
    /// Cantidad de una máquina o herramienta que posee cada almacén (stock para préstamos en vales de salida).
    /// Legacy: dbo.TMaquinasPlantas (Codigo_Pla, Codigo_Maq, Cantidad). La columna legacy Cantidad_ent
    /// (acumulado entregado) no se guarda: lo pendiente se calcula con las líneas de vale en estado Retirada.
    /// </summary>
    public class MaquinaPlanta : IAuditableEntity
    {
        public string PlantaCode { get; set; } = default!;
        public string MaquinaCode { get; set; } = default!;
        public Maquina Maquina { get; set; } = default!;

        public decimal Cantidad { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
