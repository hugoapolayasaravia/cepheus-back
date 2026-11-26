using Cepheus.Domain.Mantenimiento.Enum;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesParada.GetListadoUnidadesParada
{
    /// <summary>Una unidad (subcentro de costo con IsUnit) y su parada del día; sin registro → 0 horas / Operativo.</summary>
    public class UnidadParadaListadoItem
    {
        public string SubCentroCostoCode { get; set; } = default!;
        public string SubCentroCostoName { get; set; } = default!;
        /// <summary>Subcentro activo (el legacy pinta de rojo los inactivos).</summary>
        public bool IsActive { get; set; }
        /// <summary>Planta afectada del registro del día; sin registro, la planta del subcentro.</summary>
        public string PlantaCode { get; set; } = default!;
        public string PlantaName { get; set; } = default!;
        /// <summary>«Causa de falla» del legacy (Estado_Equ).</summary>
        public EstadoEquipo Estado { get; set; }
        /// <summary>Horas de parada no programada.</summary>
        public decimal Horas { get; set; }
        /// <summary>«Tipo de falla» del legacy (Codigo_Fal).</summary>
        public string? FallaCode { get; set; }
        public string? FallaName { get; set; }
        public bool Registrado { get; set; }
    }

    public class UnidadesParadaListadoResponse
    {
        public DateTime Fecha { get; set; }
        public int Total { get; set; }
        public int Registradas { get; set; }
        public bool Truncado { get; set; }
        public List<UnidadParadaListadoItem> Items { get; set; } = new();
    }
}
