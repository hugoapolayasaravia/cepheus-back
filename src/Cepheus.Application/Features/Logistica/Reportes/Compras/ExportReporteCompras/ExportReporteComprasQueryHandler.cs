using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;
using Cepheus.Application.Features.Logistica.Reportes.Compras.GetReporteCompras;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.Compras.ExportReporteCompras;

/// <summary>
/// Arma el Excel (.xlsx) del reporte de Compras reutilizando la misma consulta de la pantalla (GetReporteCompras),
/// así lo que se exporta es exactamente lo que se ve. Resumen: un renglón por documento. Detalle: un renglón por
/// artículo (los datos del documento se repiten para poder filtrar en Excel; los importes del documento solo van en
/// el primer renglón, para que las sumas no se dupliquen). Al final va la fila de totales.
/// </summary>
public sealed class ExportReporteComprasQueryHandler : IRequestHandler<ExportReporteComprasQuery, ExportFileResponse>
{
    private static readonly string[] CabResumen =
    {
        "Nota Ing.", "O.C.", "Guía", "F. Emisión", "TD", "Documento", "RUC", "Proveedor",
        "Neto", "IGV", "No gravable", "Renta", "I.E.S", "Servicio", "Total"
    };

    private static readonly string[] CabDetalle = CabResumen.Concat(new[] { "Código", "Descripción de artículos", "Cantidad", "Precio", "Total S/" }).ToArray();

    private sealed record Fila(object?[] V);

    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteComprasQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteComprasQuery request, CancellationToken ct)
    {
        var detalle = string.Equals(request.Vista?.Trim(), "D", StringComparison.OrdinalIgnoreCase);
        var orden = (request.Orden ?? "01").Trim();

        // La API entrega por nota de ingreso; el orden elegido se aplica aquí, igual que en la pantalla.
        var datos = await _sender.Send(new GetReporteComprasQuery(
            request.PlantaCode, request.FechaDesde, request.FechaHasta, request.Atencion,
            request.ProveedorCode, request.ComprobanteCode, "NOTA_ING", false), ct);

        var documentos = datos.Filas
            .GroupBy(f => (f.Atencion, f.DocumentoCode))
            .Select(g => g.ToList())
            .ToList();

        Func<ReporteCompraFilaResponse, IComparable> clave = orden switch
        {
            "02" => f => f.OrdenCompraCode ?? string.Empty,
            "03" => f => f.FechaEmision,
            "04" => f => f.ComprobanteCode,
            "05" => f => f.NumeroDocumento ?? string.Empty,
            "06" => f => f.ProveedorRuc ?? string.Empty,
            "07" => f => (f.ProveedorNombre ?? string.Empty).ToLowerInvariant(),
            "08" => f => f.Neto,
            _ => f => f.DocumentoCode
        };
        documentos = (request.Descendente
            ? documentos.OrderByDescending(d => clave(d[0]))
            : documentos.OrderBy(d => clave(d[0]))).ToList();

        var filas = new List<Fila>();
        foreach (var doc in documentos)
        {
            var lineas = detalle ? doc : doc.Take(1).ToList();
            for (var i = 0; i < lineas.Count; i++)
            {
                var f = lineas[i];
                var importes = !detalle || i == 0;
                object? Imp(decimal d) => importes ? (object)d : null;
                var v = new List<object?>
                {
                    f.DocumentoCode, f.OrdenCompraCode, f.NumeroGuia, f.FechaEmision.ToString("dd/MM/yyyy"),
                    f.ComprobanteCode, f.NumeroDocumento, f.ProveedorRuc, f.ProveedorNombre,
                    Imp(f.Neto), Imp(f.Igv), Imp(f.NoGravable),
                    Imp(f.Renta), Imp(f.IgvExterior), Imp(f.Servicio),
                    Imp(f.TotalDocumento)
                };
                if (detalle) v.AddRange(new object?[] { f.ArticuloCode, f.ArticuloNombre, f.Cantidad, f.Precio, f.TotalSoles });
                filas.Add(new Fila(v.ToArray()));
            }
        }

        // Fila de totales (por documento, como en la pantalla).
        var primeros = documentos.Select(d => d[0]).ToList();
        var tot = new object?[detalle ? CabDetalle.Length : CabResumen.Length];
        tot[0] = $"Total {primeros.Count} documento(s)";
        tot[8] = primeros.Sum(f => f.Neto);
        tot[9] = primeros.Sum(f => f.Igv);
        tot[10] = primeros.Sum(f => f.NoGravable);
        tot[11] = primeros.Sum(f => f.Renta);
        tot[12] = primeros.Sum(f => f.IgvExterior);
        tot[13] = primeros.Sum(f => f.Servicio);
        tot[14] = primeros.Sum(f => f.TotalDocumento);
        if (detalle) tot[19] = documentos.SelectMany(d => d).Sum(f => f.TotalSoles);
        filas.Add(new Fila(tot));

        var cabecera = detalle ? CabDetalle : CabResumen;
        var catalogo = cabecera
            .Select((h, i) => new ExportColumn<Fila>($"c{i}", h, f => f.V[i]))
            .ToList();

        var filtros = new List<string>
        {
            $"Almacén {datos.PlantaCode}",
            $"Del {datos.FechaDesde:dd/MM/yyyy} al {datos.FechaHasta:dd/MM/yyyy}"
        };

        return ExportBuilder.Build(
            _exportService, _reportSettings, _currentUser, ExportFormat.Excel,
            "Compras", detalle ? "compras_detalle" : "compras_resumen", filas, catalogo,
            null, catalogo.Select(c => c.Key).ToArray(), filtros);
    }
}
