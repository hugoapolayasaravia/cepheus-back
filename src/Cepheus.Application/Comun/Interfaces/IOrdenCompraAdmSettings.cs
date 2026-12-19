namespace Cepheus.Application.Comun.Interfaces
{
    /// <summary>
    /// Ajustes de la Orden de Compra de Administración. La implementación vive en Infrastructure y se llena
    /// desde la sección "OrdenCompraAdm" de appsettings.
    ///
    /// Reemplaza a MPlantas.monto_max_sol / monto_max_dol de la planta 'OF' que el legacy leía en
    /// w_ocompras.ue_actualiza_ordencompra para aprobar automáticamente las órdenes de poco monto.
    /// </summary>
    public interface IOrdenCompraAdmSettings
    {
        /// <summary>
        /// Monto máximo (en soles) hasta el cual la orden se aprueba sola al guardarla. 0 = desactivado.
        /// </summary>
        decimal AprobacionAutomaticaMontoMaxSoles { get; }

        /// <summary>Igual que el anterior, para órdenes en dólares. 0 = desactivado.</summary>
        decimal AprobacionAutomaticaMontoMaxDolares { get; }
    }
}
