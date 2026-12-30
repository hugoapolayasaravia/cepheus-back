using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.OrdenesTrabajoVenta.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.OrdenesTrabajoVenta.GetAnticiposDisponiblesOrdenTrabajoVenta;

public sealed class GetAnticiposDisponiblesOrdenTrabajoVentaQueryHandler
    : IRequestHandler<GetAnticiposDisponiblesOrdenTrabajoVentaQuery, List<AnticipoDisponibleResponse>>
{
    private readonly IUnitOfWork _uow;

    public GetAnticiposDisponiblesOrdenTrabajoVentaQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<AnticipoDisponibleResponse>> Handle(GetAnticiposDisponiblesOrdenTrabajoVentaQuery request, CancellationToken ct)
    {
        var cliente = OrdenTrabajoVentaRules.NormalizeFixed(request.ClienteCode, 5);
        var obra = OrdenTrabajoVentaRules.NormalizeFixed(request.ObraCode, 3);

        var anticipos = await _uow.Facturacion.Transacciones.OrdenesTrabajoVenta
            .Query().AsNoTracking()
            .Where(o => o.Type == TipoOrdenTrabajoVenta.Anticipo
                        && o.ClienteCode == cliente
                        && o.ObraCode == obra
                        && o.Status == EstadoOrdenTrabajoVenta.Activo
                        && o.PassedToProduction)
            .OrderByDescending(o => o.Code)
            .Select(o => new { o.Code, o.CotizacionNegocioCode, o.CotizacionYear, o.CotizacionMonth, o.CotizacionCode })
            .ToListAsync(ct);

        var result = new List<AnticipoDisponibleResponse>();

        foreach (var a in anticipos)
        {
            var balance = await OrdenTrabajoVentaLineas.GetAnticipoBalanceAsync(_uow, a.Code, null, ct);

            if (balance <= 0m)
            {
                continue;
            }

            var aprobacion = await _uow.Facturacion.Transacciones.OrdenesTrabajoVentaAprobaciones
                .Query().AsNoTracking()
                .Where(x => x.OrdenTrabajoCode == a.Code)
                .Select(x => new { x.Document1Number, x.DocumentType })
                .FirstOrDefaultAsync(ct);

            var negocio = await _uow.Facturacion.Transacciones.OrdenesTrabajoVentaDetalle
                .Query().AsNoTracking()
                .Where(d => d.OrdenTrabajoCode == a.Code)
                .Select(d => d.NegocioCode)
                .FirstOrDefaultAsync(ct);

            result.Add(new AnticipoDisponibleResponse
            {
                Code = a.Code,
                Balance = balance,
                NegocioCode = negocio,
                DocumentNumber = aprobacion?.Document1Number,
                DocumentType = aprobacion?.DocumentType.ToString(),
                CotizacionNegocioCode = a.CotizacionNegocioCode,
                CotizacionYear = a.CotizacionYear,
                CotizacionMonth = a.CotizacionMonth,
                CotizacionCode = a.CotizacionCode
            });
        }

        return result;
    }
}
