using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Articulos.GetArticulosPlani;

public sealed class GetArticulosPlaniQueryHandler : IRequestHandler<GetArticulosPlaniQuery, PagedResult<ArticuloPlaniResponse>>
{
    private readonly IUnitOfWork _uow;

    public GetArticulosPlaniQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<PagedResult<ArticuloPlaniResponse>> Handle(GetArticulosPlaniQuery request, CancellationToken ct)
    {
        var planta = PlaniRules.NormalizePlanta(request.PlantaCode);
        var page = Math.Max(request.PageNumber ?? 1, 1);
        var size = Math.Clamp(request.PageSize ?? 25, 1, 200);

        var stocks = _uow.Logistica.Maestros.StockArticulos.Query().AsNoTracking().Where(s => s.PlantaCode == planta);
        var pars = _uow.Logistica.Transacciones.PlaniArticuloParams.Query().AsNoTracking().Where(p => p.PlantaCode == planta);

        var q = _uow.Logistica.Maestros.Articulos.Query().AsNoTracking().Where(a => a.IsActive);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var t = request.Search.Trim();
            q = q.Where(a => a.Code.StartsWith(t) || a.Name.Contains(t));
        }

        var metodos = PlaniRules.ParseCsv(request.Metodo)?.ToList();
        if (metodos is not null) q = q.Where(a => metodos.Contains(a.PlanCode));

        var total = await q.CountAsync(ct);

        var filas = await q.OrderBy(a => a.Code)
            .Skip((page - 1) * size).Take(size)
            .Select(a => new
            {
                a.Code, a.Name, a.UnidadMedidaCode, a.SubFamiliaCode, a.PlanCode, a.AbcClass, a.LeadTimeDays,
                a.MinStock, a.MaxStock,
                Stock = stocks.Where(s => s.ArticuloCode == a.Code)
                    .Select(s => new { s.Quantity, s.MinStock, s.MaxStock }).FirstOrDefault(),
                Param = pars.Where(p => p.ArticuloCode == a.Code)
                    .Select(p => new
                    {
                        p.LeadTimeReal, p.ConsumoProm3, p.ConsumoProm12, p.StockSeguridad, p.LoteCompra, p.MultiploCompra, p.ProveedorCode
                    }).FirstOrDefault()
            })
            .ToListAsync(ct);

        var items = filas.Select(f => new ArticuloPlaniResponse(
            f.Code, f.Name, f.UnidadMedidaCode, f.SubFamiliaCode,
            string.IsNullOrWhiteSpace(f.PlanCode) ? null : f.PlanCode.Trim(), f.AbcClass.ToString(),
            f.Stock is not null,
            f.Stock?.Quantity ?? 0m,
            f.Stock?.MinStock ?? f.MinStock,
            f.Stock?.MaxStock ?? f.MaxStock,
            f.LeadTimeDays,
            f.Param?.LeadTimeReal, f.Param?.ConsumoProm3, f.Param?.ConsumoProm12,
            f.Param?.StockSeguridad ?? 0m, f.Param?.LoteCompra ?? 0m, f.Param?.MultiploCompra ?? 0m,
            f.Param?.ProveedorCode)).ToList();

        return PagedResult<ArticuloPlaniResponse>.Create(items, total, page, size);
    }
}
