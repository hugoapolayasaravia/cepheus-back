using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.GuiasRemisionVenta.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.GuiasRemisionVenta.GetGuiaImpresion;

public sealed class GuiaImpresionLineaResponse
{
    public int Line { get; set; }
    public string ProductoTipoCode { get; set; } = default!;
    public string ProductoCode { get; set; } = default!;
    public string ProductoName { get; set; } = default!;
    public string UnitCode { get; set; } = default!;
    public decimal Quantity { get; set; }
}

/// <summary>
/// Datos para imprimir la guía de remisión y el "Informe de entrega de concreto premezclado" (PB: fa_rpt_guias_venta,
/// dw_rpt_guias_venta y dw_rpt_guias_vta_premezclado).
/// </summary>
public sealed class GuiaImpresionResponse
{
    public string Number { get; set; } = default!;
    public DateTime IssueDate { get; set; }
    public string? DispatchTime { get; set; }
    public MotivoGuiaRemisionVenta Motive { get; set; }
    public EstadoGuiaRemisionVenta Status { get; set; }
    public bool IsPrinted { get; set; }

    public string PlantCode { get; set; } = default!;
    public string PlantName { get; set; } = default!;
    public string? PlantLegalName { get; set; }
    public string PlantAddress { get; set; } = default!;

    public string ClienteCode { get; set; } = default!;
    public string ClienteName { get; set; } = default!;
    public string ClienteDocumentNumber { get; set; } = default!;
    public string ObraCode { get; set; } = default!;
    public string ObraName { get; set; } = default!;

    /// <summary>Dirección de entrega (punto de llegada).</summary>
    public string Address { get; set; } = default!;
    public string? UbigeoName { get; set; }
    public string Description { get; set; } = default!;

    public string TransportistaCode { get; set; } = default!;
    public string TransportistaName { get; set; } = default!;
    public string TransportistaDocumentNumber { get; set; } = default!;
    public string? TransportistaAddress { get; set; }
    public string ChoferName { get; set; } = default!;
    public string ChoferLicense { get; set; } = default!;
    public string? VehicleBrand { get; set; }
    public string? LicensePlate { get; set; }
    public string? VehicleMtcCode { get; set; }
    public string? VehicleConfiguration { get; set; }

    public string? DocumentTypeCode { get; set; }
    public string? Document1Number { get; set; }
    public string? OrdenTrabajoCode { get; set; }
    public string? ProgramacionCode { get; set; }
    public string? PurchaseOrderNumber { get; set; }
    public string? TicketNumber { get; set; }

    public List<GuiaImpresionLineaResponse> Lineas { get; set; } = new();
}

public sealed record GetGuiaImpresionQuery(string Number) : IRequest<GuiaImpresionResponse>;

public sealed class GetGuiaImpresionQueryHandler : IRequestHandler<GetGuiaImpresionQuery, GuiaImpresionResponse>
{
    private readonly IUnitOfWork _uow;

    public GetGuiaImpresionQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<GuiaImpresionResponse> Handle(GetGuiaImpresionQuery request, CancellationToken ct)
    {
        var number = GuiaRemisionVentaRules.NormalizeNumber(request.Number);

        var g = await _uow.Facturacion.Transacciones.GuiasRemisionVenta
                    .Query().AsNoTracking()
                    .Include(x => x.Planta)
                    .Include(x => x.Cliente)
                    .Include(x => x.Obra)
                    .Include(x => x.Ubigeo)
                    .Include(x => x.Transportista)
                    .Include(x => x.Chofer)
                    .Include(x => x.Vehiculo)
                    .Include(x => x.Detalles).ThenInclude(d => d.Producto)
                    .FirstOrDefaultAsync(x => x.Number == number, ct)
                ?? throw new KeyNotFoundException($"La guía {number} no existe.");

        if (g.Status == EstadoGuiaRemisionVenta.Anulado)
        {
            throw new InvalidOperationException($"La guía {number} está anulada; no se imprime.");
        }

        string? purchaseOrder = null;
        if (!string.IsNullOrWhiteSpace(g.OrdenTrabajoCode))
        {
            purchaseOrder = await _uow.Facturacion.Transacciones.OrdenesTrabajoVenta
                .Query().AsNoTracking()
                .Where(o => o.Code == g.OrdenTrabajoCode)
                .Select(o => o.PurchaseOrderNumber)
                .FirstOrDefaultAsync(ct);
        }

        var plantAddress = string.IsNullOrWhiteSpace(g.Planta.AddressComplement)
            ? g.Planta.Address
            : $"{g.Planta.Address} {g.Planta.AddressComplement}";

        return new GuiaImpresionResponse
        {
            Number = g.Number,
            IssueDate = g.IssueDate,
            DispatchTime = g.DispatchTime,
            Motive = g.Motive,
            Status = g.Status,
            IsPrinted = g.IsPrinted,
            PlantCode = g.PlantCode,
            PlantName = g.Planta.Name,
            PlantLegalName = g.Planta.LegalName,
            PlantAddress = plantAddress,
            ClienteCode = g.ClienteCode,
            ClienteName = g.Cliente.Name,
            ClienteDocumentNumber = g.Cliente.DocumentNumber,
            ObraCode = g.ObraCode,
            ObraName = g.Obra.Description,
            Address = g.Address,
            UbigeoName = g.Ubigeo.FullAddress,
            Description = g.Description,
            TransportistaCode = g.TransportistaCode,
            TransportistaName = g.Transportista.Name,
            TransportistaDocumentNumber = g.Transportista.DocumentNumber,
            TransportistaAddress = g.Transportista.Address,
            ChoferName = g.Chofer.FullName,
            ChoferLicense = g.Chofer.DriverLicenseNumber,
            VehicleBrand = g.Vehiculo?.Brand,
            LicensePlate = g.Vehiculo?.LicensePlate,
            VehicleMtcCode = g.Vehiculo?.MtcInternalCode,
            VehicleConfiguration = g.Vehiculo?.VehicularConfiguration,
            DocumentTypeCode = g.DocumentTypeCode,
            Document1Number = g.Document1Number,
            OrdenTrabajoCode = g.OrdenTrabajoCode,
            ProgramacionCode = g.ProgramacionCode,
            PurchaseOrderNumber = purchaseOrder,
            TicketNumber = g.TicketNumber,
            Lineas = g.Detalles
                .OrderBy(d => d.Line)
                .Select(d => new GuiaImpresionLineaResponse
                {
                    Line = d.Line,
                    ProductoTipoCode = d.ProductoTipoCode,
                    ProductoCode = d.ProductoCode,
                    ProductoName = d.Producto.Name,
                    UnitCode = d.Producto.UnitCode,
                    Quantity = d.Quantity
                })
                .ToList()
        };
    }
}
