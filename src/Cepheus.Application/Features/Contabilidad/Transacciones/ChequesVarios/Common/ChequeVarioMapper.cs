using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Contabilidad.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common
{
    public static class ChequeVarioMapper
    {
        public static async Task<ChequeVarioResponse?> LoadAsync(
            IUnitOfWork uow, string code, CancellationToken cancellationToken)
        {
            var cheque = await uow.Contabilidad.Transacciones.ChequesVarios.Query()
                .AsNoTracking()
                .Include(c => c.Banco)
                .Include(c => c.Lineas).ThenInclude(l => l.CuentaContable)
                .FirstOrDefaultAsync(c => c.Code == code, cancellationToken);

            if (cheque is null)
            {
                return null;
            }

            var anexoCodes = cheque.Lineas
                .Where(l => !string.IsNullOrWhiteSpace(l.AnexoCode))
                .Select(l => l.AnexoCode!)
                .Distinct()
                .ToList();

            var anexos = anexoCodes.Count == 0
                ? new Dictionary<string, string>()
                : (await uow.Contabilidad.Maestros.Anexos.Query().AsNoTracking()
                    .Where(a => anexoCodes.Contains(a.Code))
                    .Select(a => new { a.TipoAnexoCode, a.Code, a.Name })
                    .ToListAsync(cancellationToken))
                    .ToDictionary(a => a.TipoAnexoCode + "|" + a.Code, a => a.Name ?? string.Empty);

            var detracciones = (await uow.Contabilidad.Transacciones.Detracciones.Query().AsNoTracking()
                    .Where(d => d.ChequeCode == code)
                    .OrderBy(d => d.Year).ThenBy(d => d.Period).ThenBy(d => d.LotNumber)
                    .ToListAsync(cancellationToken))
                .Select(d => new ChequeVarioDetraccionResponse
                {
                    Year = d.Year,
                    Period = d.Period,
                    LotNumber = d.LotNumber,
                    Codigo = d.Year + d.Period + d.LotNumber,
                    TotalSol = d.TotalSol,
                    AsientoCode = d.AsientoCode
                }).ToList();

            var response = Map(cheque, anexos);
            response.Detracciones = detracciones;
            return response;
        }

        public static ChequeVarioResponse Map(ChequeVario c, IReadOnlyDictionary<string, string> anexos) => new()
        {
            Code = c.Code,
            NumeroCheque = c.NumeroCheque,
            NumeroControl = c.NumeroControl,
            BancoCode = c.BancoCode,
            BancoName = c.Banco?.Name ?? string.Empty,
            CuentaBancariaNumero = c.CuentaBancariaNumero,
            CuentaContableCode = c.CuentaContableCode,
            FechaEmision = c.FechaEmision,
            PlantaCode = c.PlantaCode,
            PagarA = c.PagarA,
            Glosa = c.Glosa,
            MonedaCode = c.MonedaCode,
            TipoCambio = c.TipoCambio,
            TotalSol = c.TotalSol,
            TotalDol = c.TotalDol,
            AsientoCancelacionCode = c.AsientoCancelacionCode,
            AsientoAnulacionCode = c.AsientoAnulacionCode,
            Estado = c.Estado,
            FechaAnulacion = c.FechaAnulacion,
            ComprobanteCajaBancosImpreso = c.ComprobanteCajaBancosImpreso,
            Lineas = c.Lineas.OrderBy(l => l.Item).Select(l => new ChequeVarioLineaResponse
            {
                Item = l.Item,
                CuentaContableCode = l.CuentaContableCode,
                CuentaContableName = l.CuentaContable?.Name ?? string.Empty,
                AnexoTipoCode = l.AnexoTipoCode,
                AnexoCode = l.AnexoCode,
                AnexoName = l.AnexoCode is null || l.AnexoTipoCode is null
                    ? null
                    : anexos.GetValueOrDefault(l.AnexoTipoCode + "|" + l.AnexoCode),
                Descripcion = l.Descripcion,
                Fecha = l.Fecha,
                MontoSol = l.MontoSol,
                MontoDol = l.MontoDol,
                TipoCambio = l.TipoCambio,
                DiferenciaSol = l.DiferenciaSol,
                ComprobantePagoCode = l.ComprobantePagoCode,
                NumeroDocumento = l.NumeroDocumento,
                ProveedorCode = l.ProveedorCode,
                CajaChicaCode = l.CajaChicaCode
            }).ToList(),
            CreatedAt = c.CreatedAt,
            CreatedBy = c.CreatedBy,
            UpdatedAt = c.UpdatedAt,
            UpdatedBy = c.UpdatedBy,
            RowVersion = c.RowVersion
        };
    }
}
