using Cepheus.Domain.Comun;
using Cepheus.Domain.Facturacion.Catalogos;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Maestros;
using Cepheus.Domain.Rrhh.Maestros;

namespace Cepheus.Domain.Facturacion.Transacciones
{
    /// <summary>
    /// Programación de bomba (servicio de bombeo programado sin O.T.). Legacy: programacion.dbo.ProgramacionB.
    ///   Codigo_pbo -> Code (correlativo de 8 dígitos)      Fecha_pro -> RegisteredAt (fecha/hora de registro)
    ///   Fecha_ing + Hora_ing -> ProgramDate + ProgramTime   Codigo_ufi -> PumpCode
    ///   Codigo_cli/Codigo_obr -> ClienteCode/ObraCode       Direccion_obr, Ubigeo_obr -> Address, UbigeoCode
    ///   Volumen -> Volume   Codigo_Ele -> ElementoCode      Cod_Frecuencia -> FrequencyCode
    ///   Tubos_pbo -> Tubes  Apoyo_pbo -> Supports           Codigo_tra -> CoordinatorCode (trabajador)
    ///   Observaciones, Turno_pbo -> Turn                    Formula_tie -> EstimatedDuration  Hora_ter -> EstimatedEnd
    ///   Codigo_Est -> Status (01 Pendiente | 04 Anulada)
    /// </summary>
    public class ProgramacionBomba : IAuditableEntity
    {
        public string Code { get; set; } = default!;

        public DateTime ProgramDate { get; set; }
        public TimeOnly ProgramTime { get; set; }
        public TurnoDespacho Turn { get; set; }

        public string PumpCode { get; set; } = default!;
        public BombaConcreto Pump { get; set; } = default!;

        public string ClienteCode { get; set; } = default!;
        public Cliente Cliente { get; set; } = default!;
        public string ObraCode { get; set; } = default!;
        public Obra Obra { get; set; } = default!;

        public string Address { get; set; } = default!;
        public string? UbigeoCode { get; set; }

        public decimal Volume { get; set; }

        public string ElementoCode { get; set; } = default!;
        public ElementoConcreto Elemento { get; set; } = default!;

        public string FrequencyCode { get; set; } = default!;
        public FrecuenciaDespacho Frequency { get; set; } = default!;

        public int Tubes { get; set; }
        public int Supports { get; set; }

        public string CoordinatorCode { get; set; } = default!;
        public Trabajador Coordinator { get; set; } = default!;

        public string? Observations { get; set; }

        /// <summary>Duración estimada "hh:mm" = (Volumen / 6.5) * minutos de frecuencia / 60.</summary>
        public string EstimatedDuration { get; set; } = default!;

        /// <summary>Hora estimada de término "hh:mm" = duración + hora de inicio + 1 (regla del legacy).</summary>
        public string EstimatedEnd { get; set; } = default!;

        public EstadoProgramacion Status { get; set; } = EstadoProgramacion.Pendiente;

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
