using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.ComprobantesVenta.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.ComprobantesVenta.GetComprobanteImpresion;

public sealed class ComprobanteImpresionGuiaResponse
{
    public string Number { get; set; } = default!;
    public DateTime IssueDate { get; set; }
}

/// <summary>
/// Datos para imprimir el comprobante (PB: fa_rpt_facturas_venta / fa_rpt_facturas_venta_resumen y el informe de
/// valorizaciones ad_rpt_fac_valorizaciones): el comprobante completo más los datos de emisor, cliente, vendedor,
/// orden de compra y la fecha de cada guía facturada.
/// </summary>
public sealed class ComprobanteImpresionResponse
{
    public ComprobanteVentaResponse Comprobante { get; set; } = default!;
    public string? VendedorName { get; set; }
    public string? PlantLegalName { get; set; }
    public string? PlantAddress { get; set; }
    public string? ClienteAddress { get; set; }
    public string? ClienteUbigeoName { get; set; }
    public string? PurchaseOrderNumber { get; set; }

    /// <summary>Guías facturadas con su fecha de emisión (informe de valorización).</summary>
    public List<ComprobanteImpresionGuiaResponse> Guias { get; set; } = new();
}

public sealed record GetComprobanteImpresionQuery(string TypeCode, string Number) : IRequest<ComprobanteImpresionResponse>;

public sealed class GetComprobanteImpresionQueryHandler : IRequestHandler<GetComprobanteImpresionQuery, ComprobanteImpresionResponse>
{
    private readonly IUnitOfWork _uow;

    public GetComprobanteImpresionQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<ComprobanteImpresionResponse> Handle(GetComprobanteImpresionQuery request, CancellationToken ct)
    {
        var type = ComprobanteVentaRules.NormalizeType(request.TypeCode);
        var number = ComprobanteVentaRules.NormalizeNumber(request.Number);
        var comp = await ComprobanteVentaReader.GetAsync(_uow, type, number, ct);

        var extra = await _uow.Facturacion.Transacciones.ComprobantesVenta
            .Query().AsNoTracking()
            .Where(x => x.TypeCode == type && x.Number == number)
            .Select(x => new
            {
                VendedorName = x.Vendedor.Name,
                PlantLegalName = x.Planta.LegalName,
                PlantAddress = x.Planta.Address,
                PlantComplement = x.Planta.AddressComplement,
                ClienteAddress = x.Cliente.Address,
                ClienteUbigeo = x.Cliente.Ubigeo.FullAddress
            })
            .FirstAsync(ct);

        string? purchaseOrder = null;
        if (!string.IsNullOrWhiteSpace(comp.OrdenTrabajoCode))
        {
            purchaseOrder = await _uow.Facturacion.Transacciones.OrdenesTrabajoVenta
                .Query().AsNoTracking()
                .Where(o => o.Code == comp.OrdenTrabajoCode)
                .Select(o => o.PurchaseOrderNumber)
                .FirstOrDefaultAsync(ct);
        }

        var guiaNumbers = comp.Detalles
            .Where(d => !string.IsNullOrWhiteSpace(d.GuiaNumber))
            .Select(d => d.GuiaNumber!)
            .Distinct()
            .ToList();

        var guias = guiaNumbers.Count == 0
            ? new List<ComprobanteImpresionGuiaResponse>()
            : await _uow.Facturacion.Transacciones.GuiasRemisionVenta
                .Query().AsNoTracking()
                .Where(g => guiaNumbers.Contains(g.Number))
                .OrderBy(g => g.IssueDate).ThenBy(g => g.Number)
                .Select(g => new ComprobanteImpresionGuiaResponse { Number = g.Number, IssueDate = g.IssueDate })
                .ToListAsync(ct);

        return new ComprobanteImpresionResponse
        {
            Comprobante = comp,
            VendedorName = extra.VendedorName,
            PlantLegalName = extra.PlantLegalName,
            PlantAddress = string.IsNullOrWhiteSpace(extra.PlantComplement) ? extra.PlantAddress : $"{extra.PlantAddress} {extra.PlantComplement}",
            ClienteAddress = extra.ClienteAddress,
            ClienteUbigeoName = extra.ClienteUbigeo,
            PurchaseOrderNumber = purchaseOrder,
            Guias = guias
        };
    }
}
