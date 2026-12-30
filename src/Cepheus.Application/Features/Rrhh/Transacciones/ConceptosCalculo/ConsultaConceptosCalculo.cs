using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Domain.Rrhh.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.ConceptosCalculo
{
    public class ListadoConceptosCalculoQuery : IRequest<PagedResult<ConceptoCalculoFila>>
    {
        public string TipoTrabajadorCode { get; set; } = default!;
        public string? TrabajadorCode { get; set; }
        public string? ConceptoCode { get; set; }
        public string? Clase { get; set; }       // A = ingreso, C = descuento, P = aporte
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? SortBy { get; set; }      // concepto | nombre | formula
        public bool? SortDescending { get; set; }
    }

    /// <summary>
    /// Sin trabajador: la regla del tipo (Id nulo = el concepto solo lo tienen algunas personas).
    /// Con trabajador: la regla que le toca a esa persona (Propia = reemplaza a la del tipo).
    /// </summary>
    public class ConceptoCalculoFila
    {
        public int? Id { get; set; }
        public string ConceptoCode { get; set; } = default!;
        public string ConceptoName { get; set; } = default!;
        public string? FormulaCode { get; set; }
        public string? FormulaName { get; set; }
        public string? Expression { get; set; }
        public bool Propia { get; set; }
        public int Personas { get; set; }
        public byte[]? RowVersion { get; set; }
    }

    public class ListadoConceptosCalculoQueryHandler
        : IRequestHandler<ListadoConceptosCalculoQuery, PagedResult<ConceptoCalculoFila>>
    {
        private readonly IUnitOfWork _uow;

        public ListadoConceptosCalculoQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<ConceptoCalculoFila>> Handle(
            ListadoConceptosCalculoQuery request, CancellationToken cancellationToken)
        {
            var tipo = (request.TipoTrabajadorCode ?? string.Empty).Trim().ToUpper();
            var trabajador = request.TrabajadorCode?.Trim().ToUpper();
            var page = Math.Max(1, request.PageNumber ?? 1);
            var size = Math.Clamp(request.PageSize ?? 25, 1, 200);

            if (!string.IsNullOrEmpty(trabajador))
                await ConceptoCalculoRules.ExigirDelTipoAsync(_uow, trabajador, tipo, cancellationToken);

            var reglas = await _uow.Rrhh.Transacciones.PlanillaConceptosFormulas.Query().AsNoTracking()
                .Where(a => a.TipoTrabajadorCode == tipo)
                .ToListAsync(cancellationToken);

            var formulaCodes = reglas.Where(r => r.FormulaCode != null).Select(r => r.FormulaCode!).Distinct().ToList();
            var formulas = (await _uow.Rrhh.Catalogos.FormulasPlanilla.Query().AsNoTracking()
                    .Where(f => formulaCodes.Contains(f.Code))
                    .ToListAsync(cancellationToken))
                .ToDictionary(f => f.Code);
            var conceptoCodes = reglas.Select(r => r.ConceptoCode).Distinct().ToList();
            var nombres = (await _uow.Rrhh.Catalogos.Conceptos.Query().AsNoTracking()
                    .Where(c => conceptoCodes.Contains(c.Code))
                    .ToListAsync(cancellationToken))
                .ToDictionary(c => c.Code, c => c.Name);

            var filas = reglas.GroupBy(r => r.ConceptoCode).Select(g =>
            {
                var general = g.FirstOrDefault(r => r.TrabajadorCode == null);
                PlanillaConceptoFormula? propia = string.IsNullOrEmpty(trabajador)
                    ? null
                    : g.FirstOrDefault(r => r.TrabajadorCode == trabajador);
                var regla = propia ?? general;

                // En la vista de una persona no se muestran los conceptos que solo tienen otras.
                if (regla is null && !string.IsNullOrEmpty(trabajador)) return null;

                var formula = regla?.FormulaCode is { } f ? formulas.GetValueOrDefault(f) : null;
                return new ConceptoCalculoFila
                {
                    Id = regla?.Id,
                    ConceptoCode = g.Key,
                    ConceptoName = nombres.GetValueOrDefault(g.Key) ?? g.Key,
                    FormulaCode = regla?.FormulaCode,
                    FormulaName = formula?.Name,
                    Expression = formula?.Expression,
                    Propia = propia is not null,
                    Personas = g.Count(r => r.TrabajadorCode != null),
                    RowVersion = regla?.RowVersion
                };
            }).Where(x => x is not null).Select(x => x!);

            if (!string.IsNullOrWhiteSpace(request.ConceptoCode))
            {
                var concepto = request.ConceptoCode.Trim().ToUpper();
                filas = filas.Where(x => x.ConceptoCode == concepto);
            }

            if (!string.IsNullOrWhiteSpace(request.Clase))
            {
                var clase = request.Clase.Trim().ToUpper();
                filas = filas.Where(x => x.ConceptoCode.StartsWith(clase));
            }

            var desc = request.SortDescending == true;
            Func<ConceptoCalculoFila, string> orden = request.SortBy?.ToLower() switch
            {
                "nombre" => x => x.ConceptoName,
                "formula" => x => x.FormulaCode ?? string.Empty,
                _ => x => x.ConceptoCode
            };
            var lista = (desc ? filas.OrderByDescending(orden) : filas.OrderBy(orden))
                .ThenBy(x => x.ConceptoCode)
                .ToList();

            return PagedResult<ConceptoCalculoFila>.Create(
                lista.Skip((page - 1) * size).Take(size).ToList(), lista.Count, page, size);
        }
    }

    /// <summary>Personas que tienen una regla propia para un concepto.</summary>
    public record PersonasConceptoQuery(string TipoTrabajadorCode, string ConceptoCode) : IRequest<IReadOnlyList<PersonaConcepto>>;

    public record PersonaConcepto(string TrabajadorCode, string TrabajadorName, string? FormulaCode);

    public class PersonasConceptoQueryHandler : IRequestHandler<PersonasConceptoQuery, IReadOnlyList<PersonaConcepto>>
    {
        private readonly IUnitOfWork _uow;

        public PersonasConceptoQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IReadOnlyList<PersonaConcepto>> Handle(PersonasConceptoQuery request, CancellationToken cancellationToken)
        {
            var tipo = (request.TipoTrabajadorCode ?? string.Empty).Trim().ToUpper();
            var concepto = (request.ConceptoCode ?? string.Empty).Trim().ToUpper();

            var filas = await (
                    from a in _uow.Rrhh.Transacciones.PlanillaConceptosFormulas.Query().AsNoTracking()
                    where a.TipoTrabajadorCode == tipo && a.ConceptoCode == concepto && a.TrabajadorCode != null
                    join t in _uow.Rrhh.Maestros.Trabajadores.Query().AsNoTracking() on a.TrabajadorCode equals t.Code
                    orderby t.Code
                    select new { t.Code, t.PaternalSurname, t.MaternalSurname, t.FirstNames, a.FormulaCode })
                .ToListAsync(cancellationToken);

            return filas.Select(x => new PersonaConcepto(
                    x.Code,
                    string.Join(' ', new[] { x.PaternalSurname, x.MaternalSurname, x.FirstNames }
                        .Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p!.Trim())),
                    x.FormulaCode))
                .ToList();
        }
    }

    /// <summary>Fórmulas activas de un tipo de trabajador.</summary>
    public record FormulasTipoQuery(string TipoTrabajadorCode) : IRequest<IReadOnlyList<FormulaTipo>>;

    public record FormulaTipo(string Code, string Name, string Expression);

    public class FormulasTipoQueryHandler : IRequestHandler<FormulasTipoQuery, IReadOnlyList<FormulaTipo>>
    {
        private readonly IUnitOfWork _uow;

        public FormulasTipoQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IReadOnlyList<FormulaTipo>> Handle(FormulasTipoQuery request, CancellationToken cancellationToken)
        {
            var tipo = (request.TipoTrabajadorCode ?? string.Empty).Trim().ToUpper();
            return await _uow.Rrhh.Catalogos.FormulasPlanilla.Query().AsNoTracking()
                .Where(f => f.TipoTrabajadorCode == tipo && f.IsActive)
                .OrderBy(f => f.Code)
                .Select(f => new FormulaTipo(f.Code, f.Name, f.Expression))
                .ToListAsync(cancellationToken);
        }
    }
}
