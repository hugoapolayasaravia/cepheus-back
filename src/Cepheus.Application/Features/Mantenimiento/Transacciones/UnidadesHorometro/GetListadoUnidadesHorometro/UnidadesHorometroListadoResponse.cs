using Cepheus.Domain.Mantenimiento.Enum;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesHorometro.GetListadoUnidadesHorometro
{
    /// <summary>Una unidad (subcentro de costo con IsUnit) y su horómetro del día; sin registro → 0 / Operativo.</summary>
    public class UnidadHorometroListadoItem
    {
        public string SubCentroCostoCode { get; set; } = default!;
        public string SubCentroCostoName { get; set; } = default!;
        /// <summary>Subcentro activo (el legacy pinta de rojo los inactivos).</summary>
        public bool IsActive { get; set; }
        /// <summary>Planta afectada del registro del día; sin registro, la planta del subcentro.</summary>
        public string PlantaCode { get; set; } = default!;
        public string PlantaName { get; set; } = default!;
        public EstadoEquipo Estado { get; set; }
        public decimal Horometro { get; set; }
        public string? EquipoCode { get; set; }
        public string? EquipoName { get; set; }
        /// <summary>Hay un registro de horómetro para esa fecha.</summary>
        public bool Registrado { get; set; }
    }

    public class UnidadesHorometroListadoResponse
    {
        public DateTime Fecha { get; set; }
        /// <summary>Total de unidades que cumplen el filtro (puede superar las devueltas).</summary>
        public int Total { get; set; }
        public int Registradas { get; set; }
        public bool Truncado { get; set; }
        public List<UnidadHorometroListadoItem> Items { get; set; } = new();
    }
}
