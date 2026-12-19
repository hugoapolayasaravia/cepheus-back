using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Features.Logistica.Transacciones.Aprobaciones.Common;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Transacciones;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.Common
{
    /// <summary>
    /// Legacy (w_ocompras.ue_actualiza_ordencompra): si la suma de las líneas no supera el monto máximo
    /// configurado para la moneda (y no es cero) la orden queda Aprobada sin aprobador; si no, Pendiente.
    /// El monto máximo (legacy MPlantas.monto_max_sol / monto_max_dol de la planta 'OF') ahora viene de
    /// IOrdenCompraAdmSettings; 0 desactiva la aprobación automática.
    /// </summary>
    public static class OrdenCompraAdmAprobacionAutomatica
    {
        public static bool Aplica(IOrdenCompraAdmSettings settings, OrdenCompraAdministracion orden)
        {
            if (orden.Estado != EstadoOrdenCompraAdministracion.Pendiente) return false;

            var maximo = string.Equals(orden.MonedaCode, AprobacionTipos.MonedaSoles, StringComparison.OrdinalIgnoreCase)
                ? settings.AprobacionAutomaticaMontoMaxSoles
                : settings.AprobacionAutomaticaMontoMaxDolares;

            return maximo > 0 && orden.NetoCompra > 0 && orden.NetoCompra <= maximo;
        }

        /// <summary>Aprueba la orden si corresponde. Devuelve true si la aprobó.</summary>
        public static bool Aplicar(IOrdenCompraAdmSettings settings, OrdenCompraAdministracion orden)
        {
            if (!Aplica(settings, orden)) return false;

            orden.Estado = EstadoOrdenCompraAdministracion.Aprobado;
            orden.AprobadoPor = OrdenCompraAdmRules.AprobadoAutomaticamente;
            orden.FechaAprobacion = DateTime.Now;
            return true;
        }
    }
}
