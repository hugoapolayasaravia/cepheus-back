using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.Common
{
    /// <summary>
    /// Al REGISTRAR solo se admiten maestros activos. Al EDITAR se exige "activo" únicamente a los
    /// valores que cambian: una orden antigua puede conservar un proveedor o comprador que luego se dio de baja.
    /// (Las búsquedas / filtros sí admiten cualquier estado para ubicar documentos antiguos.)
    /// </summary>
    public static class OrdenCompraAdmActivosGuard
    {
        public static async Task ValidarCabeceraAsync(
            IUnitOfWork uow,
            IOrdenCompraAdmCabecera r,
            OrdenCompraAdministracion? actual,
            CancellationToken ct)
        {
            var errores = new List<string>();

            async Task Revisar(string etiqueta, string? nuevo, string? previo, Func<string, Task<bool?>> activo)
            {
                if (string.IsNullOrWhiteSpace(nuevo)) return;
                var code = nuevo.Trim().ToUpperInvariant();
                if (actual is not null && string.Equals(code, previo, StringComparison.OrdinalIgnoreCase)) return;

                if (await activo(code) == false)
                {
                    errores.Add($"{etiqueta} {code} está inactivo.");
                }
            }

            var L = uow.Logistica;

            await Revisar("El comprobante de pago", r.ComprobantePagoCode, actual?.ComprobantePagoCode,
                c => uow.Comunes.ComprobantesPago.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("El proveedor", r.ProveedorCode, actual?.ProveedorCode,
                c => L.Maestros.Proveedores.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("El comprador", r.CompradorCode, actual?.CompradorCode,
                c => L.Catalogos.Compradores.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("La moneda", r.MonedaCode, actual?.MonedaCode,
                c => uow.Comunes.Monedas.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("El lugar de envío", r.LugarEnvioCode, actual?.LugarEnvioCode,
                c => L.Catalogos.LugaresEnvio.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("La forma de pago", r.FormaPagoCode, actual?.FormaPagoCode,
                c => L.Catalogos.FormasPago.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("El trámite", r.TramiteCode, actual?.TramiteCode,
                c => L.Catalogos.Tramites.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("La nota", r.NotaCompraCode, actual?.NotaCompraCode,
                c => L.Catalogos.NotasCompra.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));
            await Revisar("La unidad de negocio", r.UnidadNegocioCode, actual?.UnidadNegocioCode,
                c => L.Catalogos.UnidadesNegocio.Query().Where(x => x.Code == c).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct));

            if (errores.Count > 0)
            {
                throw new InvalidOperationException(string.Join(" ", errores));
            }
        }

        /// <summary>Línea nueva (previo = null) o línea editada (previo = valores actuales de la línea).</summary>
        public static async Task ValidarLineaAsync(
            IUnitOfWork uow,
            string subCentroCostoCode,
            string unidadMedidaCode,
            OrdenCompraAdministracionDetalle? previo,
            CancellationToken ct)
        {
            var errores = new List<string>();

            var subcentro = subCentroCostoCode.Trim().ToUpperInvariant();
            if (previo is null || !string.Equals(subcentro, previo.SubCentroCostoCode, StringComparison.OrdinalIgnoreCase))
            {
                var activo = await uow.Logistica.Maestros.SubCentrosCosto.Query()
                    .Where(x => x.Code == subcentro).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct);
                if (activo == false) errores.Add($"El subcentro de costo {subcentro} está inactivo.");
            }

            var um = unidadMedidaCode.Trim().ToUpperInvariant();
            if (previo is null || !string.Equals(um, previo.UnidadMedidaCode, StringComparison.OrdinalIgnoreCase))
            {
                var activo = await uow.Logistica.Catalogos.UnidadesMedida.Query()
                    .Where(x => x.Code == um).Select(x => (bool?)x.IsActive).FirstOrDefaultAsync(ct);
                if (activo == false) errores.Add($"La unidad de medida {um} está inactiva.");
            }

            if (errores.Count > 0)
            {
                throw new InvalidOperationException(string.Join(" ", errores));
            }
        }
    }
}
