using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.OrdenesTrabajoVenta.GetAnticiposDisponiblesOrdenTrabajoVenta;

/// <summary>Anticipo que se puede descontar (equivale a dbo.ges_sp_listado_ot_anticipo del sistema anterior).</summary>
public sealed class AnticipoDisponibleResponse
{
    public string Code { get; set; } = default!;
    public decimal Balance { get; set; }
    public string? NegocioCode { get; set; }
    public string? DocumentNumber { get; set; }
    public string? DocumentType { get; set; }
    public string? CotizacionNegocioCode { get; set; }
    public string? CotizacionYear { get; set; }
    public string? CotizacionMonth { get; set; }
    public string? CotizacionCode { get; set; }
}

/// <summary>
/// Lista las OT de Anticipo del cliente y obra que están Activas, con pase a producción y con saldo mayor a cero
/// (igual que ges_sp_listado_ot_anticipo). El saldo usa el cálculo vigente del backend (ver OrdenTrabajoVentaLineas.GetAnticipoBalanceAsync).
/// </summary>
public sealed record GetAnticiposDisponiblesOrdenTrabajoVentaQuery(string ClienteCode, string ObraCode)
    : IRequest<List<AnticipoDisponibleResponse>>;
