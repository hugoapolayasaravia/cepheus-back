using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.CreateFiltro;

public sealed class CreateFiltroCommandHandler : IRequestHandler<CreateFiltroCommand, PlaniFiltroResponse>
{
    private readonly IUnitOfWork _uow;

    public CreateFiltroCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<PlaniFiltroResponse> Handle(CreateFiltroCommand request, CancellationToken ct)
    {
        var planta = PlaniRules.NormalizePlanta(request.PlantaCode);

        var existe = await _uow.Comunes.Plantas.Query().AsNoTracking().AnyAsync(p => p.Code == planta, ct);
        if (!existe)
            throw new KeyNotFoundException($"La planta {planta} no existe.");

        var metodos = PlaniRules.ParseCsv(request.Metodo);
        if (metodos is not null && metodos.Any(m => !System.Enum.TryParse<MetodoPlanificacion>(m, ignoreCase: true, out _)))
            throw new InvalidOperationException(
                "Método inválido. Valores: " + string.Join(", ", System.Enum.GetNames<MetodoPlanificacion>()));

        var abcs = PlaniRules.ParseCsv(request.Abc);
        if (abcs is not null && abcs.Any(a => !System.Enum.TryParse<AbcClass>(a, ignoreCase: true, out _)))
            throw new InvalidOperationException("Clasificación ABC inválida. Valores: A, B, C.");

        var filtro = new PlaniFiltro
        {
            PlantaCode = planta,
            Nombre = request.Nombre.Trim(),
            Metodo = PlaniRules.NormalizeCsv(request.Metodo),
            Abc = PlaniRules.NormalizeCsv(request.Abc),
            Familia = PlaniRules.NormalizeCsv(request.Familia),
            SubFamilia = PlaniRules.NormalizeCsv(request.SubFamilia),
            Proveedor = PlaniRules.NormalizeCsv(request.Proveedor),
            FamiliaExcluir = PlaniRules.NormalizeCsv(request.FamiliaExcluir),
            SubFamiliaExcluir = PlaniRules.NormalizeCsv(request.SubFamiliaExcluir),
            ArticuloDesde = string.IsNullOrWhiteSpace(request.ArticuloDesde) ? null : request.ArticuloDesde.Trim(),
            ArticuloHasta = string.IsNullOrWhiteSpace(request.ArticuloHasta) ? null : request.ArticuloHasta.Trim(),
            ConConsumo = request.ConConsumo,
            ConStock = request.ConStock,
            ConCompra = request.ConCompra,
            TodosActivos = request.TodosActivos,
            IsActive = true
        };

        await _uow.Logistica.Transacciones.PlaniFiltros.AddAsync(filtro, ct);
        await _uow.SaveChangesAsync(ct);

        return FiltroMapper.ToResponse(filtro);
    }
}
