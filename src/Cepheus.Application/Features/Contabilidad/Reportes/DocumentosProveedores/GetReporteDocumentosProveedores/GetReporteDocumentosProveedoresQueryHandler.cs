using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Reportes.Common;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Reportes.DocumentosProveedores.GetReporteDocumentosProveedores;

/// <summary>
/// Solo lectura y sin SQL dinámico: reemplaza com_sp_Lis_Documentos. La fecha de proceso del legacy (FecProceso_dco) es la
/// fecha de registro del documento (CreatedAt), igual que en el mantenimiento de documentos de compra.
/// </summary>
public sealed class GetReporteDocumentosProveedoresQueryHandler
    : IRequestHandler<GetReporteDocumentosProveedoresQuery, ReporteDocumentosProveedoresResponse>
{
    private readonly IUnitOfWork _uow;

    public GetReporteDocumentosProveedoresQueryHandler(IUnitOfWork uow) => _uow = uow;

    /// <summary>Valores de la lista «Origen» del legacy: C Contabilidad, L Logística, J Caja chica, T Transportes.</summary>
    public static OrigenDocumentoCompra? MapOrigen(string? origen)
        => origen?.Trim().ToUpperInvariant() switch
        {
            "C" => OrigenDocumentoCompra.Contabilidad,
            "L" => OrigenDocumentoCompra.Logistica,
            "J" => OrigenDocumentoCompra.CajaChica,
            "T" => OrigenDocumentoCompra.Transportes,
            _ => null
        };

    public async Task<ReporteDocumentosProveedoresResponse> Handle(
        GetReporteDocumentosProveedoresQuery request, CancellationToken ct)
    {
        var (desde, hastaExcl) = ReporteContabilidadRules.Rango(request.FechaDesde, request.FechaHasta);
        var proveedor = ReporteContabilidadRules.Filtro(request.ProveedorCode);
        var origen = MapOrigen(request.Origen);

        var query = _uow.Contabilidad.Transacciones.DocumentosCompra.Query().AsNoTracking()
            .Where(d => d.CreatedAt >= desde && d.CreatedAt < hastaExcl);

        if (proveedor is not null) query = query.Where(d => d.ProveedorCode == proveedor);
        if (origen.HasValue) query = query.Where(d => d.Origen == origen.Value);

        var datos = await query
            .OrderBy(d => d.CreatedAt).ThenBy(d => d.ComprobantePagoCode).ThenBy(d => d.NumeroDocumento)
            .Select(d => new
            {
                Planta = d.Detalles.OrderBy(x => x.ItemNumber).Select(x => x.PlantaCode).FirstOrDefault(),
                d.ComprobantePagoCode,
                d.NumeroDocumento,
                d.ProveedorCode,
                Ruc = d.Proveedor.DocumentNumber,
                Nombre = d.Proveedor.LegalName,
                d.FechaEmision,
                d.FechaRecepcion,
                d.MonedaCode,
                d.Origen,
                d.ParcialSol,
                d.IgvSol,
                d.TotalSol,
                d.AsientoProvisionCode
            })
            .ToListAsync(ct);

        var filas = datos.Select(d => new ReporteDocumentoProveedorFilaResponse(
                d.Planta?.Trim() ?? string.Empty, d.ComprobantePagoCode.Trim(), d.NumeroDocumento.Trim(),
                d.ProveedorCode.Trim(), d.Ruc, d.Nombre, d.FechaEmision, d.FechaRecepcion, d.MonedaCode,
                d.Origen.ToString(), d.ParcialSol, d.IgvSol, d.TotalSol, d.AsientoProvisionCode))
            .ToList();

        return new ReporteDocumentosProveedoresResponse(
            desde, hastaExcl.AddDays(-1), filas.Count,
            filas.Sum(f => f.NetoSol), filas.Sum(f => f.IgvSol), filas.Sum(f => f.TotalSol), filas);
    }
}
