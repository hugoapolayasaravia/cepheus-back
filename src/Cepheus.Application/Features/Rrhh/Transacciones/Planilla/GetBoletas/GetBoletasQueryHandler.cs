using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Common;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.GetBoletas
{
    public class GetBoletasQueryHandler : IRequestHandler<GetBoletasQuery, BoletasResult>
    {
        private readonly IUnitOfWork _uow;
        private readonly IReportSettings _reportes;

        public GetBoletasQueryHandler(IUnitOfWork uow, IReportSettings reportes)
        {
            _uow = uow;
            _reportes = reportes;
        }

        public async Task<BoletasResult> Handle(GetBoletasQuery request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = (request.WeekCode ?? string.Empty).Trim();
            var tipo = (request.TipoTrabajadorCode ?? string.Empty).Trim().ToUpper();
            var semana = await PeriodoPlanilla.ResolverAsync(_uow, year, week, tipo, cancellationToken);

            var consulta = _uow.Rrhh.Transacciones.PlanillasTrabajador.Query().AsNoTracking()
                .Where(p => p.Year == year && p.WeekCode == week && p.TipoTrabajadorCode == tipo);
            if (!string.IsNullOrWhiteSpace(request.TrabajadorCode))
            {
                var code = request.TrabajadorCode.Trim().ToUpper();
                consulta = consulta.Where(p => p.TrabajadorCode == code);
            }

            var planillas = await consulta.Include(p => p.Lineas).ToListAsync(cancellationToken);
            if (planillas.Count == 0)
                throw new KeyNotFoundException("No hay planilla procesada para emitir boletas.");

            var codes = planillas.Select(p => p.TrabajadorCode).ToList();

            var personas = (await _uow.Rrhh.Maestros.Trabajadores.Query().AsNoTracking()
                    .Where(t => codes.Contains(t.Code))
                    .Select(t => new { t.Code, t.PaternalSurname, t.MaternalSurname, t.FirstNames })
                    .ToListAsync(cancellationToken))
                .ToDictionary(t => t.Code);

            var laborales = (await _uow.Rrhh.Maestros.TrabajadorLaborals.Query().AsNoTracking()
                    .Where(l => l.IsActive && codes.Contains(l.TrabajadorCode))
                    .Select(l => new
                    {
                        l.TrabajadorCode,
                        l.FechaIngreso,
                        l.SubAreaCode,
                        SubArea = l.SubArea != null ? l.SubArea.Name : null,
                        SubOcupacion = l.SubOcupacion != null ? l.SubOcupacion.Name : null,
                        Ocupacion = l.Ocupacion != null ? l.Ocupacion.Name : null,
                        Cargo = l.Cargo != null ? l.Cargo.Name : null
                    })
                    .ToListAsync(cancellationToken))
                .GroupBy(l => l.TrabajadorCode)
                .ToDictionary(g => g.Key, g => g.Last());

            var pensiones = (await _uow.Rrhh.Maestros.TrabajadorPensions.Query().AsNoTracking()
                    .Where(x => x.IsActive && codes.Contains(x.TrabajadorCode))
                    .Select(x => new { x.TrabajadorCode, x.AfpCode, x.NumeroAfp, Afp = x.Afp != null ? x.Afp.Name : null })
                    .ToListAsync(cancellationToken))
                .GroupBy(x => x.TrabajadorCode)
                .ToDictionary(g => g.Key, g => g.Last());

            var documentos = (await _uow.Rrhh.Maestros.TrabajadorDocumentos.Query().AsNoTracking()
                    .Where(d => codes.Contains(d.TrabajadorCode))
                    .Select(d => new { d.TrabajadorCode, d.DocumentNumber, d.IsPrimary })
                    .ToListAsync(cancellationToken))
                .GroupBy(d => d.TrabajadorCode)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(d => d.IsPrimary).First().DocumentNumber);

            var conceptoCodes = planillas.SelectMany(p => p.Lineas).Select(l => l.ConceptoCode).Distinct().ToList();
            var conceptos = (await _uow.Rrhh.Catalogos.Conceptos.Query().AsNoTracking()
                    .Where(c => conceptoCodes.Contains(c.Code))
                    .Select(c => new { c.Code, c.Name, c.ShortName })
                    .ToListAsync(cancellationToken))
                .ToDictionary(c => c.Code, c => string.IsNullOrWhiteSpace(c.ShortName) ? c.Name : c.ShortName!);

            var boletas = planillas.Select(p =>
                {
                    var t = personas.GetValueOrDefault(p.TrabajadorCode);
                    var l = laborales.GetValueOrDefault(p.TrabajadorCode);
                    var pension = pensiones.GetValueOrDefault(p.TrabajadorCode);
                    var apellidos = string.Join(' ', new[] { t?.PaternalSurname, t?.MaternalSurname }
                        .Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!.Trim()));
                    var nombre = string.Join(", ", new[] { apellidos, t?.FirstNames?.Trim() }
                        .Where(x => !string.IsNullOrWhiteSpace(x)));

                    return new Boleta(
                        p.TrabajadorCode,
                        nombre,
                        documentos.GetValueOrDefault(p.TrabajadorCode),
                        l?.SubArea is null ? null : $"{l.SubAreaCode}  {l.SubArea}",
                        l?.SubOcupacion ?? l?.Ocupacion ?? l?.Cargo,
                        l?.FechaIngreso,
                        // Vale la AFP con la que se calculó, no la que tenga hoy la ficha.
                        p.AfpCode is null ? null : pension?.AfpCode == p.AfpCode ? pension.Afp ?? p.AfpCode : p.AfpCode,
                        p.AfpCode is null ? null : pension?.NumeroAfp,
                        p.SueldoBasico,
                        p.HorasOrdinarias, p.Horas25, p.Horas35, p.Horas40, p.HorasDescanso,
                        p.Lineas.OrderBy(x => x.ConceptoCode)
                            .Select(x => new BoletaLinea(x.ConceptoCode, conceptos.GetValueOrDefault(x.ConceptoCode) ?? x.ConceptoCode, x.Amount))
                            .ToList(),
                        p.TotalIngresos, p.TotalDescuentos, p.TotalAportes, p.Neto);
                })
                .OrderBy(b => b.Nombre).ThenBy(b => b.TrabajadorCode)
                .ToList();

            return new BoletasResult(
                _reportes.CompanyRuc, _reportes.EmployerRegistry,
                week, semana.StartDate, semana.EndDate, boletas, semana.Mensual);
        }
    }
}
