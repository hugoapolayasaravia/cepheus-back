using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Formulas.GetFormulas;

public sealed class GetFormulasQueryHandler : IRequestHandler<GetFormulasQuery, IReadOnlyList<FormulaConceptoResponse>>
{
    private readonly IUnitOfWork _uow;

    public GetFormulasQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<IReadOnlyList<FormulaConceptoResponse>> Handle(GetFormulasQuery request, CancellationToken ct)
    {
        var conceptos = await _uow.Logistica.Transacciones.PlaniFormulaConceptos.Query().AsNoTracking()
            .Include(c => c.Opciones).ThenInclude(o => o.Parametros)
            .OrderBy(c => c.Code)
            .ToListAsync(ct);

        return conceptos.Select(c => new FormulaConceptoResponse(
            c.Code,
            c.Name,
            c.FormulaDefault,
            c.IsActive,
            c.Opciones.OrderBy(o => o.Code, StringComparer.Ordinal).Select(o => new FormulaOpcionResponse(
                o.Code, o.Descripcion, o.Formula, o.IsActive, o.RequiereParametros, o.DescripcionParametros,
                o.Parametros.OrderBy(p => p.Code, StringComparer.Ordinal).Select(p => new FormulaParametroResponse(
                    p.Code, p.Descripcion, p.ValorDefault, p.TipoDato, p.Obligatorio, p.Origen)).ToList()
            )).ToList()
        )).ToList();
    }
}
