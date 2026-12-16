using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Reportes.Common;
using Cepheus.Domain.Contabilidad.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Reportes.CancelacionesProveedores.GetReporteCancelacionesProveedores;

/// <summary>
/// Solo lectura y sin SQL dinámico: reemplaza com_Listado_Cheques_Proveedores (que armaba el SELECT por concatenación
/// y, cuando se pedía una operación, omitía el WHERE). Une los documentos de compra de la cancelación con los de venta
/// de los cheques Clientes y Mixtos, como el UNION ALL del legacy. Orden del legacy: RUC ascendente y operación descendente.
/// </summary>
public sealed class GetReporteCancelacionesProveedoresQueryHandler
    : IRequestHandler<GetReporteCancelacionesProveedoresQuery, ReporteCancelacionesProveedoresResponse>
{
    private readonly IUnitOfWork _uow;

    public GetReporteCancelacionesProveedoresQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<ReporteCancelacionesProveedoresResponse> Handle(
        GetReporteCancelacionesProveedoresQuery request, CancellationToken ct)
    {
        var operacion = ReporteContabilidadRules.Operacion(request.Operacion);

        IQueryable<PagoProveedor> pagos = _uow.Contabilidad.Transacciones.PagosProveedor.Query().AsNoTracking();
        DateTime? fechaDesde = null;
        DateTime? fechaHasta = null;

        if (operacion is not null)
        {
            pagos = pagos.Where(p => p.Code == operacion);
        }
        else
        {
            var (desde, hastaExcl) = ReporteContabilidadRules.Rango(request.FechaDesde!.Value, request.FechaHasta!.Value);
            fechaDesde = desde;
            fechaHasta = hastaExcl.AddDays(-1);
            pagos = pagos.Where(p => p.FechaEmision >= desde && p.FechaEmision < hastaExcl);

            var cheque = ReporteContabilidadRules.Filtro(request.NumeroCheque);
            if (cheque is not null) pagos = pagos.Where(p => p.NumeroCheque == cheque);

            var numero = ReporteContabilidadRules.Filtro(request.NumeroComprobanteRetencion);
            if (numero is not null) pagos = pagos.Where(p => p.NumeroComprobanteRetencion == numero);

            var banco = ReporteContabilidadRules.Filtro(request.BancoCode);
            if (banco is not null) pagos = pagos.Where(p => p.BancoCode == banco);

            var ruc = ReporteContabilidadRules.Filtro(request.Ruc);
            if (ruc is not null) pagos = pagos.Where(p => p.Proveedor.DocumentNumber == ruc);
        }

        var cabeceras = await pagos.Select(p => new
        {
            p.Code,
            p.Tipo,
            Ruc = p.Proveedor.DocumentNumber,
            Nombre = p.Proveedor.LegalName,
            p.FechaEmision,
            p.NumeroCheque,
            p.BancoCode,
            BancoNombre = p.Banco.Name,
            p.NumeroComprobanteRetencion,
            p.Estado,
            p.ComprobanteCajaBancosImpreso
        }).ToListAsync(ct);

        if (cabeceras.Count == 0)
        {
            return new ReporteCancelacionesProveedoresResponse(fechaDesde, fechaHasta, 0, 0, 0m, Array.Empty<ReporteCancelacionFilaResponse>());
        }

        var compras = await _uow.Contabilidad.Transacciones.PagoProveedorDetalles.Query().AsNoTracking()
            .Where(d => pagos.Any(p => p.Code == d.PagoCode))
            .Select(d => new
            {
                d.PagoCode,
                d.ComprobantePagoCode,
                d.NumeroDocumento,
                FechaDocumento = d.DocumentoCompra.FechaEmision,
                d.AsientoProvisionCode,
                d.TotalSol,
                d.PagoSol
            }).ToListAsync(ct);

        var ventas = await _uow.Facturacion.Transacciones.ChequesMixtosDocumentos.Query().AsNoTracking()
            .Where(v => pagos.Any(p => p.Code == v.ChequeCode))
            .Select(v => new
            {
                PagoCode = v.ChequeCode,
                ComprobantePagoCode = v.TypeCode,
                NumeroDocumento = v.DocumentNumber,
                FechaDocumento = v.DocumentDate,
                AsientoProvisionCode = v.ProvisionEntryNumber,
                TotalSol = v.DocumentTotalSoles,
                PagoSol = v.PaidSoles
            }).ToListAsync(ct);

        var lineasPorPago = compras.Select(c => (c.PagoCode, Origen: "C", c.ComprobantePagoCode, c.NumeroDocumento, c.FechaDocumento, c.AsientoProvisionCode, c.TotalSol, c.PagoSol))
            .Concat(ventas.Select(v => (v.PagoCode, Origen: "V", v.ComprobantePagoCode, v.NumeroDocumento, v.FechaDocumento, v.AsientoProvisionCode, v.TotalSol, v.PagoSol)))
            .ToLookup(l => l.PagoCode);

        var filas = new List<ReporteCancelacionFilaResponse>();
        foreach (var c in cabeceras.OrderBy(x => x.Ruc, StringComparer.Ordinal).ThenByDescending(x => x.Code, StringComparer.Ordinal))
        {
            foreach (var l in lineasPorPago[c.Code]
                         .OrderBy(x => x.Origen, StringComparer.Ordinal)
                         .ThenBy(x => x.ComprobantePagoCode, StringComparer.Ordinal)
                         .ThenBy(x => x.NumeroDocumento, StringComparer.Ordinal))
            {
                filas.Add(new ReporteCancelacionFilaResponse(
                    c.Code, c.Tipo.ToString(), c.Ruc, c.Nombre, c.FechaEmision, c.NumeroCheque,
                    c.BancoCode, c.BancoNombre, c.NumeroComprobanteRetencion, c.Estado.ToString(),
                    c.ComprobanteCajaBancosImpreso, l.Origen, l.ComprobantePagoCode.Trim(), l.NumeroDocumento.Trim(),
                    l.FechaDocumento, l.AsientoProvisionCode, l.TotalSol, l.PagoSol));
            }
        }

        return new ReporteCancelacionesProveedoresResponse(
            fechaDesde, fechaHasta,
            filas.Select(f => f.OperacionCode).Distinct().Count(),
            filas.Count,
            filas.Sum(f => f.PagoSol),
            filas);
    }
}
