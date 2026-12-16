using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;
using Cepheus.Application.Features.Contabilidad.Reportes.CancelacionesProveedores.GetReporteCancelacionesProveedores;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Reportes.CancelacionesProveedores.ExportReporteCancelacionesProveedores;

/// <summary>
/// Arma el Excel reutilizando la misma consulta de la pantalla, así lo que se exporta es lo que se ve.
/// Un renglón por documento cancelado y, al final, la fila de totales.
/// </summary>
public sealed class ExportReporteCancelacionesProveedoresQueryHandler
    : IRequestHandler<ExportReporteCancelacionesProveedoresQuery, ExportFileResponse>
{
    private static readonly string[] Cab =
    {
        "RUC", "Razón social", "Operación", "Tipo", "F. Emisión", "Banco", "Cheque", "Comp. retención", "Estado",
        "Impreso", "Origen", "TD", "Documento", "F. Emisión doc.", "Asiento provisión", "Monto doc.", "Pago"
    };

    private sealed record Fila(object?[] V);

    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteCancelacionesProveedoresQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteCancelacionesProveedoresQuery request, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetReporteCancelacionesProveedoresQuery(
            request.Ruc, request.BancoCode, request.NumeroCheque, request.NumeroComprobanteRetencion,
            request.Operacion, request.FechaDesde, request.FechaHasta), ct);

        var filas = datos.Filas.Select(f => new Fila(new object?[]
        {
            f.ProveedorRuc, f.ProveedorNombre, f.OperacionCode, f.Tipo, f.FechaEmision.ToString("dd/MM/yyyy"),
            f.BancoNombre, f.NumeroCheque, f.NumeroComprobanteRetencion, f.Estado,
            f.Impreso ? "Sí" : "No", f.Origen == "V" ? "Venta" : "Compra", f.ComprobantePagoCode, f.NumeroDocumento,
            f.FechaEmisionDocumento.ToString("dd/MM/yyyy"), f.AsientoProvisionCode, f.TotalDocumentoSol, f.PagoSol
        })).ToList();

        var tot = new object?[Cab.Length];
        tot[0] = $"Total {datos.TotalOperaciones} operación(es)";
        tot[16] = datos.TotalPagoSol;
        filas.Add(new Fila(tot));

        var catalogo = Cab.Select((h, i) => new ExportColumn<Fila>($"c{i}", h, f => f.V[i])).ToList();

        var filtros = new List<string>();
        if (!string.IsNullOrWhiteSpace(request.Operacion))
        {
            filtros.Add($"Operación {request.Operacion.Trim()}");
        }
        else
        {
            if (datos.FechaDesde.HasValue && datos.FechaHasta.HasValue)
                filtros.Add($"Del {datos.FechaDesde:dd/MM/yyyy} al {datos.FechaHasta:dd/MM/yyyy}");
            if (!string.IsNullOrWhiteSpace(request.Ruc)) filtros.Add($"RUC {request.Ruc.Trim()}");
            if (!string.IsNullOrWhiteSpace(request.BancoCode)) filtros.Add($"Banco {request.BancoCode.Trim()}");
            if (!string.IsNullOrWhiteSpace(request.NumeroCheque)) filtros.Add($"Cheque {request.NumeroCheque.Trim()}");
            if (!string.IsNullOrWhiteSpace(request.NumeroComprobanteRetencion)) filtros.Add($"Comp. retención {request.NumeroComprobanteRetencion.Trim()}");
        }

        return ExportBuilder.Build(
            _exportService, _reportSettings, _currentUser, ExportFormat.Excel,
            "Cancelaciones a Proveedores", "cancelaciones_proveedores", filas, catalogo,
            null, catalogo.Select(c => c.Key).ToArray(), filtros);
    }
}
