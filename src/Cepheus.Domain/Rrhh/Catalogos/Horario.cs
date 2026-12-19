using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>
    /// Horario de trabajo del trabajador. Catálogo del módulo RRHH.
    ///
    /// Fuente: script RRHH provisto (rrhh.horario).
    /// Mapeo columnas script -> propiedades profesionales:
    ///   codigo  -> Code (PK natural, autogenerado correlativamente por la
    ///              aplicación — mismo patrón que Comunes.Banco / Logística.Familia)
    ///   nombre  -> Name
    ///   activo  -> IsActive
    /// </summary>
    public class Horario : IAuditableEntity
    {
        /// <summary>
        /// Código del horario (PK natural, hasta 20 caracteres, correlativo).
        /// </summary>
        public string Code { get; set; } = default!;

        public string Name { get; set; } = default!;
        /// <summary>Tipo de horario (legacy: cod_item_tta): 001 = 08 horas, 002 = 48 horas, 003 = refrigerio almuerzos, 004 = refrigerio cenas.</summary>
        public string ScheduleType { get; set; } = "001";
        /// <summary>Horario con refrigerio (legacy: horref_trh).</summary>
        public bool HasMeals { get; set; }
        /// <summary>Tope de horas ordinarias (legacy: codigo_tth).</summary>
        public string? TopeHorasOrdinariasCode { get; set; }
        public TopeHorasOrdinarias? TopeHorasOrdinarias { get; set; }

        public bool IsActive { get; set; } = true;

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}