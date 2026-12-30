using Cepheus.Application.Comun.Interfaces;

namespace Cepheus.Infrastructure.Services
{
    /// <summary>
    /// Se bindea desde la sección "Detraccion" de appsettings (ver InfrastructureServiceRegistration).
    /// </summary>
    public class DetraccionSettings : IDetraccionSettings
    {
        public string AdquirienteName { get; set; } = string.Empty;
        public string AdquirienteRuc { get; set; } = string.Empty;
        public string BancoCode { get; set; } = string.Empty;

        // Valores que el legacy tenía fijos en w_reg_detraccion; se pueden cambiar en appsettings.
        public string VentaCuenta { get; set; } = "00000317209";
        public string VentaTipoBien { get; set; } = "009";
    }
}
