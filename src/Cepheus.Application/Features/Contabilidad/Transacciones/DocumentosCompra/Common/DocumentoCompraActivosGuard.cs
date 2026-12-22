using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.Common;
using Cepheus.Domain.Contabilidad.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common
{
    /// <summary>
    /// Al REGISTRAR solo se admiten maestros activos. Al EDITAR se exige "activo" únicamente a los valores que cambian
    /// (un documento antiguo puede conservar un proveedor o una cuenta que luego se dio de baja).
    /// Las búsquedas / filtros sí admiten cualquier estado.
    /// </summary>
    public static class DocumentoCompraActivosGuard
    {
        public static async Task ValidarCabeceraAsync(
            IUnitOfWork uow, IDocumentoCompraCabecera r, DocumentoCompra? actual, CancellationToken ct)
        {
            var errores = new List<string>();

            async Task Revisar(string etiqueta, string? nuevo, string? previo, Func<string, Task<bool?>> activo)
            {
                if (string.IsNullOrWhiteSpace(nuevo)) return;
                var code = nuevo.Trim().ToUpperInvariant();
                if (actual is not null && string.Equals(code, previo, StringComparison.OrdinalIgnoreCase)) return;
                if (await activo(code) == false) errores.Add($"{etiqueta} {code} está inactivo.");
            }

            await Revisar("El comprobante de pago", r.ComprobantePagoCode, actual?.ComprobantePagoCode,
                c => uow.Comunes.ComprobantesPago.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("El proveedor", r.ProveedorCode, actual?.ProveedorCode,
                c => uow.Logistica.Maestros.Proveedores.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("La forma de pago", r.FormaPagoCode, actual?.FormaPagoCode,
                c => uow.Logistica.Catalogos.FormasPago.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("La moneda", r.MonedaCode, actual?.MonedaCode,
                c => uow.Comunes.Monedas.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("El tipo de bien", r.TipoBienCode, actual?.TipoBienCode,
                c => uow.Facturacion.Catalogos.TiposBien.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("El tipo de operación", r.TipoOperacionCode, actual?.TipoOperacionCode,
                c => uow.Facturacion.Catalogos.TiposOperacion.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));

            if (errores.Count > 0) throw new InvalidOperationException(string.Join(" ", errores));
        }

        /// <summary>Línea nueva (previo = null) o línea editada (previo = valores actuales de la línea).</summary>
        public static async Task ValidarLineaAsync(
            IUnitOfWork uow, string plantaCode, string cuentaCode, string unidadMedidaCode,
            DocumentoCompraDetalle? previo, CancellationToken ct)
        {
            var errores = new List<string>();

            async Task Revisar(string etiqueta, string nuevo, string? anterior, Func<string, Task<bool?>> activo)
            {
                var code = nuevo.Trim().ToUpperInvariant();
                if (previo is not null && string.Equals(code, anterior, StringComparison.OrdinalIgnoreCase)) return;
                if (await activo(code) == false) errores.Add($"{etiqueta} {code} está inactiva.");
            }

            await Revisar("La planta", plantaCode, previo?.PlantaCode,
                c => uow.Comunes.Plantas.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("La cuenta contable", cuentaCode, previo?.CuentaContableCode,
                c => uow.Contabilidad.Maestros.CuentasContables.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("La unidad de medida", unidadMedidaCode, previo?.UnidadMedidaCode,
                c => uow.Logistica.Catalogos.UnidadesMedida.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));

            if (errores.Count > 0) throw new InvalidOperationException(string.Join(" ", errores));
        }

        /// <summary>
        /// Vencimiento = emisión + días de la forma de pago (legacy). Solo la forma de pago "10" admite fecha libre;
        /// con ella se respeta la fecha digitada.
        /// </summary>
        public static async Task<DateTime> CalcularVencimientoAsync(
            IUnitOfWork uow, string formaPagoCode, DateTime emision, DateTime vencimientoDigitado, CancellationToken ct)
        {
            var code = formaPagoCode.Trim().ToUpperInvariant();
            if (code == DocumentoCompraRules.FormaPagoFechaLibre) return vencimientoDigitado.Date;

            var dias = await uow.Logistica.Catalogos.FormasPago.Query()
                .Where(f => f.Code == code).Select(f => (int?)f.Days).FirstOrDefaultAsync(ct);
            return dias is null ? vencimientoDigitado.Date : emision.Date.AddDays(dias.Value);
        }
    }
}
