namespace Cepheus.Application.Comun.Interfaces
{
    /// <summary>
    /// Ajustes de la Detracción de Adquiriente. La implementación vive en Infrastructure y se llena
    /// desde la sección "Detraccion" de appsettings.
    /// </summary>
    public interface IDetraccionSettings
    {
        /// <summary>Razón social de la empresa adquiriente (va en la cabecera del archivo de depósito masivo; máx. 35 caracteres).</summary>
        string AdquirienteName { get; }

        /// <summary>RUC de la empresa adquiriente (11 dígitos).</summary>
        string AdquirienteRuc { get; }

        /// <summary>
        /// Código (Comunes.Banco) del Banco de la Nación. De ese banco se toma la cuenta de detracciones
        /// del proveedor en ProveedorCuenta.
        /// </summary>
        string BancoCode { get; }

        /// <summary>
        /// Cuenta de detracciones de la empresa (11 dígitos) que va en cada línea del archivo de depósito de
        /// Detracciones de Venta. El legacy la tenía escrita en la ventana (00000317209).
        /// </summary>
        string VentaCuenta { get; }

        /// <summary>
        /// Código del tipo de bien (3 dígitos) de cada línea del archivo de depósito de Detracciones de Venta.
        /// El legacy lo tenía escrito en la ventana (009).
        /// </summary>
        string VentaTipoBien { get; }
    }
}
