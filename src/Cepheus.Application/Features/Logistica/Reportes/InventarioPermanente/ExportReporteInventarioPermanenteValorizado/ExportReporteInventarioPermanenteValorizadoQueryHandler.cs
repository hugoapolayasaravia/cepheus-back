using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using Cepheus.Application.Features.Logistica.Reportes.InventarioPermanente.GetReporteInventarioPermanenteValorizado;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.InventarioPermanente.ExportReporteInventarioPermanenteValorizado;

/// <summary>Excel del Inventario Permanente Valorizado: reutiliza la consulta de la pantalla (mismo valorizador del Kardex).</summary>
public sealed class ExportReporteInventarioPermanenteValorizadoQueryHandler
    : IRequestHandler<ExportReporteInventarioPermanenteValorizadoQuery, ExportFileResponse>
{
    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteInventarioPermanenteValorizadoQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteInventarioPermanenteValorizadoQuery r, CancellationToken ct)
    {
        var resumen = !string.Equals(r.Vista?.Trim(), "D", StringComparison.OrdinalIgnoreCase);
        var datos = await _sender.Send(new GetReporteInventarioPermanenteValorizadoQuery(
            r.PlantaCode, r.FechaDesde, r.FechaHasta, r.FamiliaCode, r.FamiliaHastaCode, r.SubFamiliaCode, r.SubFamilia2Code, resumen), ct);

        string[] cab;
        List<object?[]> filas;
        if (resumen)
        {
            cab = new[] { "Código", "Descripción", "UM", "Stock inicial", "Ingresos", "Salidas", "Stock actual", "Costo inicial", "Máx. costo ingreso", "Máx. costo salida", "Costo promedio", "Importe inicial", "Importe ingresos", "Importe salidas", "Importe final" };
            filas = datos.Articulos.Select(a => new object?[] { a.ArticuloCode, a.ArticuloNombre, a.UnidadMedidaCode, a.SaldoInicial.Cantidad, a.CantidadIngresos, a.CantidadSalidas, a.SaldoFinal.Cantidad, a.SaldoInicial.CostoPromedio, a.MaxCostoIngreso, a.MaxCostoSalida, a.SaldoFinal.CostoPromedio, a.SaldoInicial.Importe, a.ImporteIngresos, a.ImporteSalidas, a.SaldoFinal.Importe }).ToList();
        }
        else
        {
            cab = new[] { "Código", "Descripción", "UM", "Fecha", "Documento", "Origen", "Ingreso", "Costo ingreso", "Salida", "Costo salida", "Saldo", "Costo promedio", "Importe saldo", "Anulado" };
            filas = new List<object?[]>();
            foreach (var a in datos.Articulos)
            {
                filas.Add(new object?[] { a.ArticuloCode, a.ArticuloNombre, a.UnidadMedidaCode, null, "SALDO INICIAL", null, null, null, null, null, a.SaldoInicial.Cantidad, a.SaldoInicial.CostoPromedio, a.SaldoInicial.Importe, null });
                foreach (var m in a.Movimientos)
                    filas.Add(new object?[] { a.ArticuloCode, a.ArticuloNombre, a.UnidadMedidaCode, m.Fecha.ToString("dd/MM/yyyy"), m.DocumentoCode, m.Origen, m.Ingreso, m.CostoIngreso, m.Salida, m.CostoSalida, m.Saldo, m.CostoPromedio, m.ImporteSaldo, m.Anulado ? "SI" : null });
            }
        }

        var filtros = new List<string> { $"Almacén {datos.PlantaCode}", $"Del {datos.FechaDesde:dd/MM/yyyy} al {datos.FechaHasta:dd/MM/yyyy}", $"Importe final S/ {datos.ImporteFinal:N2}" };
        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser, "Inventario Permanente Valorizado", resumen ? "inventario_valorizado_resumen" : "inventario_valorizado_detalle", cab, filas, filtros);
    }
}
