namespace Cepheus.Application.Comun.Interfaces
{
    /// <summary>
    /// Ajustes del Cheque Clientes-Proveedores. La implementación vive en Infrastructure y se llena
    /// desde la sección "ChequeMixto" de appsettings.
    ///
    /// En el legacy el asiento del cheque mixto lleva la diferencia entre lo que se carga a la cuenta del
    /// proveedor y lo que se abona (retención + banco) a estas cuentas (gs_ctadiferenciag / gs_ctadiferenciap).
    /// </summary>
    public interface IChequeMixtoSettings
    {
        /// <summary>Cuenta (8 dígitos) a la que se ABONA la diferencia cuando el cargo supera al abono.</summary>
        string CuentaGananciaDiferencia { get; }

        /// <summary>Cuenta (8 dígitos) a la que se CARGA la diferencia cuando el abono supera al cargo.</summary>
        string CuentaPerdidaDiferencia { get; }
    }
}
