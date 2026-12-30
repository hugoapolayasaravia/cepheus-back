using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.GetProgramacionesConcretoPaginated;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.ExportProgramacionesConcreto;

/// <summary>
/// Reporte "Lista de programación" (PB: dw_ges_rpt_programacion_otrabajo = Modelo 1 y _otrabajo1 = Modelo 2).
/// Mismos filtros que el listado, sin paginar. Model: 1 (con producto, vendedor y laboratorio) o 2 (con apoyo y observaciones).
/// </summary>
public sealed class ExportProgramacionesConcretoQuery : ExportListQueryBase, IRequest<ExportFileResponse>
{
    public int? Model { get; set; }

    public string? pro { get; set; }
    public string? ord { get; set; }
    public string? cli { get; set; }
    public string? obr { get; set; }
    public string? ven { get; set; }
    public string? pla { get; set; }
    public string? est { get; set; }
    public DateTime? fecha_pro { get; set; }
    public DateTime? fIni { get; set; }
    public DateTime? fFin { get; set; }
}

public sealed class ExportProgramacionesConcretoQueryHandler : IRequestHandler<ExportProgramacionesConcretoQuery, ExportFileResponse>
{
    private static string EstadoText(EstadoProgramacion s) => s switch
    {
        EstadoProgramacion.Pendiente => "Pendiente",
        EstadoProgramacion.Anulada => "Anulada",
        EstadoProgramacion.Cerrada => "Cerrada",
        _ => s.ToString()
    };

    private static readonly IReadOnlyList<ExportColumn<ProgramacionConcretoListadoResponse>> Catalogo =
        new List<ExportColumn<ProgramacionConcretoListadoResponse>>
        {
            new("fecha", "Fecha", f => f.ProgramDate.ToString("dd/MM/yyyy")),
            new("hora", "Hora", f => f.ProgramTime),
            new("codigo", "Código", f => f.Code),
            new("ot", "O.T.", f => f.OrdenTrabajoCode),
            new("cliente", "Cliente", f => f.ClienteName),
            new("obra", "Obra", f => f.ObraName),
            new("direccion", "Dirección", f => f.Address),
            new("producto", "Descripción del producto", f => f.ProductoName),
            new("cantidad", "Cantidad", f => f.Quantity),
            new("aprobada", "M3 aprobados", f => f.ApprovedQuantity),
            new("entregada", "M3 entregados", f => f.DeliveredQuantity),
            new("saldo", "M3 saldo", f => f.BalanceQuantity),
            new("vendedor", "Vendedor", f => f.VendedorName),
            new("elemento", "Elemento", f => f.ElementoName),
            new("bomba", "Bomba", f => f.PumpCode),
            new("apoyo", "Apy", f => f.Support),
            new("frecuencia", "Frec. (min)", f => f.FrequencyMinutes),
            new("observaciones", "Observaciones", f => f.TransportObservations),
            new("lab", "Lab", f => ExportBuilder.SiNo(f.RequiresLabService)),
            new("planta", "Pla", f => f.PlantCode),
            new("estado", "Est", f => EstadoText(f.Status)),
        };

    // Modelo 1: Fecha, Hora, Código, Cliente, Dirección, Producto, Cantidad, Vendedor, Elemento, Bomba, Lab, Pla, Est
    private static readonly string[] Modelo1 =
        { "fecha", "hora", "codigo", "cliente", "direccion", "producto", "cantidad", "vendedor", "elemento", "bomba", "lab", "planta", "estado" };

    // Modelo 2: Fecha, Hora, Código, Cliente, Dirección, Apy, Bomba, Observaciones, Cantidad, Elemento, Pla, Est
    private static readonly string[] Modelo2 =
        { "fecha", "hora", "codigo", "cliente", "direccion", "apoyo", "bomba", "observaciones", "cantidad", "elemento", "planta", "estado" };

    private readonly IUnitOfWork _uow;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportProgramacionesConcretoQueryHandler(
        IUnitOfWork uow, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _uow = uow;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportProgramacionesConcretoQuery request, CancellationToken ct)
    {
        var formato = request.Format ?? ExportFormat.Excel;

        var filtros = new GetProgramacionesConcretoPaginatedQuery
        {
            pro = request.pro, ord = request.ord, cli = request.cli, obr = request.obr, ven = request.ven,
            pla = request.pla, est = request.est, fecha_pro = request.fecha_pro, fIni = request.fIni, fFin = request.fFin
        };

        var rows = await GetProgramacionesConcretoPaginatedQueryHandler.BuildQuery(_uow, filtros)
            .OrderBy(x => x.ProgramDate).ThenBy(x => x.ProgramTime).ThenBy(x => x.Code)
            .Take(ExportBuilder.MaxFilas(formato) + 1)
            .ToListAsync(ct);

        var items = rows.Select(GetProgramacionesConcretoPaginatedQueryHandler.Map).ToList();

        var modelo = request.Model == 2 ? 2 : 1;
        var extras = new List<string?> { $"Modelo {modelo}" };

        if (request.fIni.HasValue && request.fFin.HasValue)
        {
            extras.Add($"Del {request.fIni:dd/MM/yyyy} al {request.fFin:dd/MM/yyyy}");
        }
        else if (request.fecha_pro.HasValue)
        {
            extras.Add($"Fecha: {request.fecha_pro:dd/MM/yyyy}");
        }

        var total = items.Where(i => i.Status != EstadoProgramacion.Anulada).Sum(i => i.Quantity);
        extras.Add($"Total cantidad: {total:0.##}");

        return ExportBuilder.Build(
            _exportService, _reportSettings, _currentUser, formato,
            "Reporte de programación de órdenes de trabajo", "programacion_ot", items, Catalogo,
            request.Columns, modelo == 2 ? Modelo2 : Modelo1,
            ExportBuilder.Filtros(request.Search, request.IsActive, extras.ToArray()));
    }
}
