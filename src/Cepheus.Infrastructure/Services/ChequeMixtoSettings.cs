using Cepheus.Application.Comun.Interfaces;

namespace Cepheus.Infrastructure.Services
{
    /// <summary>
    /// Se bindea desde la sección "ChequeMixto" de appsettings (ver InfrastructureServiceRegistration).
    /// </summary>
    public class ChequeMixtoSettings : IChequeMixtoSettings
    {
        public string CuentaGananciaDiferencia { get; set; } = string.Empty;
        public string CuentaPerdidaDiferencia { get; set; } = string.Empty;
    }
}
