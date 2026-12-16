using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;
using Cepheus.Application.Features.Contabilidad.Reportes.EstadoCuentaProveedores.GetReporteEstadoCuentaProveedores;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Reportes.EstadoCuentaProveedores.ExportReporteEstadoCuentaProveedores;

/// <summary>Excel del estado de cuenta: un renglón por documento pendiente y la fila de totales al final.</summary>
public sealed class ExportReporteEstadoCuentaProveedoresQueryHandler
    : IRequestHandler<ExportReporteEstadoCuentaProveedoresQuery, ExportFileResponse>
{
    private static readonly string[] Cab =
    {
        "Planta", "Código", "RUC", "Proveedor", "TD", "Documento", "F. Emisión", "F. Recepción", "F. Vencimiento", "Días",
        "Neto", "Pendiente", "0 - 7", "8 - 15", "16 - 30", "31 - 45", "46 a más"
    };

    private sealed record Fila(object?[] V);

    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteEstadoCuentaProveedoresQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteEstadoCuentaProveedoresQuery request, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetReporteEstadoCuentaProveedoresQuery(
            request.PlantaCode, request.ProveedorCode, request.FechaCorte), ct);

        var filas = datos.Filas.Select(f => new Fila(new object?[]
        {
            f.PlantaCode, f.ProveedorCode, f.ProveedorRuc, f.ProveedorNombre, f.ComprobantePagoCode, f.NumeroDocumento,
            f.FechaEmision.ToString("dd/MM/yyyy"), f.FechaRecepcion.ToString("dd/MM/yyyy"), f.FechaVencimiento.ToString("dd/MM/yyyy"), f.Dias,
            f.TotalSol, f.PendienteSol, f.Periodo1Sol, f.Periodo2Sol, f.Periodo3Sol, f.Periodo4Sol, f.Periodo5Sol
        })).ToList();

        var tot = new object?[Cab.Length];
        tot[0] = $"Total {datos.TotalDocumentos} documento(s)";
        tot[10] = datos.TotalSol;
        tot[11] = datos.PendienteSol;
        tot[12] = datos.Periodo1Sol;
        tot[13] = datos.Periodo2Sol;
        tot[14] = datos.Periodo3Sol;
        tot[15] = datos.Periodo4Sol;
        tot[16] = datos.Periodo5Sol;
        filas.Add(new Fila(tot));

        var catalogo = Cab.Select((h, i) => new ExportColumn<Fila>($"c{i}", h, f => f.V[i])).ToList();

        var filtros = new List<string> { $"Al {datos.FechaCorte:dd/MM/yyyy}" };
        if (!string.IsNullOrWhiteSpace(request.PlantaCode) && !request.PlantaCode.Trim().Equals("ZZ", StringComparison.OrdinalIgnoreCase))
            filtros.Add($"Planta {request.PlantaCode.Trim()}");
        if (!string.IsNullOrWhiteSpace(request.ProveedorCode)) filtros.Add($"Proveedor {request.ProveedorCode.Trim()}");

        return ExportBuilder.Build(
            _exportService, _reportSettings, _currentUser, ExportFormat.Excel,
            "Estado de Cuenta Proveedores", "estado_cuenta_proveedores", filas, catalogo,
            null, catalogo.Select(c => c.Key).ToArray(), filtros);
    }
}
