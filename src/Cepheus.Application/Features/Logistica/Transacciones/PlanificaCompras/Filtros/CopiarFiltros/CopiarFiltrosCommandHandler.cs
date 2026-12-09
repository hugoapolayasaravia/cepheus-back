using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using Cepheus.Domain.Logistica.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.CopiarFiltros;

public sealed class CopiarFiltrosCommandHandler : IRequestHandler<CopiarFiltrosCommand, CopiarFiltrosResponse>
{
    private const string Sufijo = " (Copia)";

    private readonly IUnitOfWork _uow;

    public CopiarFiltrosCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<CopiarFiltrosResponse> Handle(CopiarFiltrosCommand request, CancellationToken ct)
    {
        var origen = PlaniRules.NormalizePlanta(request.PlantaOrigenCode);
        var destino = PlaniRules.NormalizePlanta(request.PlantaDestinoCode);

        var plantas = await _uow.Comunes.Plantas.Query().AsNoTracking()
            .Where(p => p.Code == origen || p.Code == destino)
            .Select(p => p.Code)
            .ToListAsync(ct);

        if (!plantas.Contains(origen)) throw new KeyNotFoundException($"La planta origen {origen} no existe.");
        if (!plantas.Contains(destino)) throw new KeyNotFoundException($"La planta destino {destino} no existe.");

        var tx = _uow.Logistica.Transacciones;
        var filtros = await tx.PlaniFiltros.Query().AsNoTracking()
            .Where(f => f.PlantaCode == origen)
            .ToListAsync(ct);

        foreach (var f in filtros)
        {
            var nombre = f.Nombre.Length + Sufijo.Length > 100 ? f.Nombre[..(100 - Sufijo.Length)] : f.Nombre;

            await tx.PlaniFiltros.AddAsync(new PlaniFiltro
            {
                PlantaCode = destino,
                Nombre = nombre + Sufijo,
                Metodo = f.Metodo,
                Abc = f.Abc,
                Familia = f.Familia,
                SubFamilia = f.SubFamilia,
                Proveedor = f.Proveedor,
                FamiliaExcluir = f.FamiliaExcluir,
                SubFamiliaExcluir = f.SubFamiliaExcluir,
                ArticuloDesde = f.ArticuloDesde,
                ArticuloHasta = f.ArticuloHasta,
                ConConsumo = f.ConConsumo,
                ConStock = f.ConStock,
                ConCompra = f.ConCompra,
                TodosActivos = f.TodosActivos,
                IsActive = f.IsActive
            }, ct);
        }

        await _uow.SaveChangesAsync(ct);

        return new CopiarFiltrosResponse(filtros.Count, "Filtros copiados exitosamente");
    }
}
