using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;
using Cepheus.Application.Features.Contabilidad.Reportes.DocumentosProveedores.GetReporteDocumentosProveedores;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Reportes.DocumentosProveedores.ExportReporteDocumentosProveedores;

/// <summary>Excel de documentos de proveedores: un renglón por documento y la fila de totales al final.</summary>
public sealed class ExportReporteDocumentosProveedoresQueryHandler
    : IRequestHandler<ExportReporteDocumentosProveedoresQuery, ExportFileResponse>
{
    private static readonly string[] Cab =
    {
        "Planta", "TD", "Documento", "Código", "RUC", "Proveedor", "F. Emisión", "F. Entrega", "Mon.", "Origen",
        "Neto", "IGV", "Total", "Asiento"
    };

    private sealed record Fila(object?[] V);

    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteDocumentosProveedoresQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteDocumentosProveedoresQuery request, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetReporteDocumentosProveedoresQuery(
            request.ProveedorCode, request.Origen, request.FechaDesde, request.FechaHasta), ct);

        var filas = datos.Filas.Select(f => new Fila(new object?[]
        {
            f.PlantaCode, f.ComprobantePagoCode, f.NumeroDocumento, f.ProveedorCode, f.ProveedorRuc, f.ProveedorNombre,
            f.FechaEmision.ToString("dd/MM/yyyy"), f.FechaRecepcion.ToString("dd/MM/yyyy"), f.MonedaCode, f.Origen,
            f.NetoSol, f.IgvSol, f.TotalSol, f.AsientoProvisionCode
        })).ToList();

        var tot = new object?[Cab.Length];
        tot[0] = $"Total {datos.TotalDocumentos} documento(s)";
        tot[10] = datos.NetoSol;
        tot[11] = datos.IgvSol;
        tot[12] = datos.TotalSol;
        filas.Add(new Fila(tot));

        var catalogo = Cab.Select((h, i) => new ExportColumn<Fila>($"c{i}", h, f => f.V[i])).ToList();

        var filtros = new List<string> { $"Del {datos.FechaDesde:dd/MM/yyyy} al {datos.FechaHasta:dd/MM/yyyy}" };
        if (!string.IsNullOrWhiteSpace(request.ProveedorCode)) filtros.Add($"Proveedor {request.ProveedorCode.Trim()}");
        var origen = GetReporteDocumentosProveedoresQueryHandler.MapOrigen(request.Origen);
        if (origen.HasValue) filtros.Add($"Origen {origen.Value}");

        return ExportBuilder.Build(
            _exportService, _reportSettings, _currentUser, ExportFormat.Excel,
            "Documentos de Proveedores", "documentos_proveedores", filas, catalogo,
            null, catalogo.Select(c => c.Key).ToArray(), filtros);
    }
}
