// Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdministracion/Common/OrdenCompraAdministracionRules.cs
using Cepheus.Application.Features.Logistica.Transacciones.Aprobaciones.Common;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.Common
{
    public static class OrdenCompraAdmRules
    {
        /// <summary>
        /// Código en TipoTransaccion para la Orden de Compra de Administración ("OA").
        /// El arranque de la API lo crea si no existe (OrdenCompraAdmSeeder); los RangoAprobacion y
        /// AprobadorAsignado se configuran luego con ese código, igual que para OC/OS.
        /// </summary>
        public const string TipoTransaccionOCA = AprobacionTipos.OrdenCompraAdm;

        /// <summary>Nombre con el que se siembra el tipo de transacción.</summary>
        public const string TipoTransaccionOCANombre = "ORDEN DE COMPRA ADMINISTRACION";

        /// <summary>
        /// La OC de Administración no pertenece a un almacén. La bandeja de aprobación y la matriz de
        /// aprobación trabajan con planta, así que se usa la planta 'OF' (oficina), la misma que el
        /// legacy tomaba para esta orden (w_ocompras: plt = 'OF').
        /// </summary>
        public const string PlantaAprobacion = AprobacionTipos.PlantaAdministracion;

        /// <summary>Se guarda en AprobadoPor cuando la orden se aprueba sola por monto (legacy: Usuario_Apro = '').</summary>
        public const string AprobadoAutomaticamente = "AUTOMATICO";

        /// <summary>Largo del correlativo (Codigo_Com char(6)).</summary>
        public const int CorrelativeLength = 6;
    }
}
