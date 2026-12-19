using Cepheus.Application.Comun.Interfaces;

namespace Cepheus.Infrastructure.Services
{
    /// <summary>Se bindea desde la sección "OrdenCompraAdm" de appsettings (ver InfrastructureServiceRegistration).</summary>
    public class OrdenCompraAdmSettings : IOrdenCompraAdmSettings
    {
        public decimal AprobacionAutomaticaMontoMaxSoles { get; set; }
        public decimal AprobacionAutomaticaMontoMaxDolares { get; set; }
    }
}
