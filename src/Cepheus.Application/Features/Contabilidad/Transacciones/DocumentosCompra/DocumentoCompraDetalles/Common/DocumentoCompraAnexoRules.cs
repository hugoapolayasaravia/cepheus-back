using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.Common
{
    /// <summary>
    /// Legacy: el anexo de la línea depende de la cuenta contable. Si la cuenta maneja tipo de anexo, el anexo es obligatorio
    /// y del mismo tipo; si no lo maneja, la línea no lleva anexo.
    /// </summary>
    public static class DocumentoCompraAnexoRules
    {
        public static async Task<string?> ValidarAsync(
            IUnitOfWork uow, string? cuentaCode, string? anexoTipoCode, string? anexoCode, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(cuentaCode)) return null;
            var cta = cuentaCode.Trim().ToUpperInvariant();

            var cuenta = await uow.Contabilidad.Maestros.CuentasContables.Query()
                .AsNoTracking()
                .Where(c => c.Code == cta)
                .Select(c => new { c.TipoAnexoCode })
                .FirstOrDefaultAsync(ct);
            if (cuenta is null) return null; // la existencia de la cuenta la valida otra regla

            var tipoCuenta = string.IsNullOrWhiteSpace(cuenta.TipoAnexoCode) ? null : cuenta.TipoAnexoCode.Trim().ToUpperInvariant();
            var tipoLinea = string.IsNullOrWhiteSpace(anexoTipoCode) ? null : anexoTipoCode.Trim().ToUpperInvariant();
            var anexo = string.IsNullOrWhiteSpace(anexoCode) ? null : anexoCode.Trim();

            if (tipoCuenta is null)
            {
                return tipoLinea is null && anexo is null
                    ? null
                    : $"La cuenta {cta} no maneja anexo.";
            }

            if (tipoLinea is null || anexo is null)
            {
                return $"La cuenta {cta} requiere un anexo de tipo {tipoCuenta}.";
            }

            return tipoLinea == tipoCuenta
                ? null
                : $"El anexo debe ser del tipo {tipoCuenta} que maneja la cuenta {cta}.";
        }
    }
}
