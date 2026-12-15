using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Mantenimiento.Reportes.Common;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Mantenimiento.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Reportes.OrdenesTrabajo;

/// <summary>Consultas de solo lectura (sin SQL dinámico) que reemplazan los SP legado del módulo de Mantenimiento.</summary>
public sealed class ReportesOTHandlers :
    IRequestHandler<GetProgramaDiarioQuery, List<ProgramaDiarioFila>>,
    IRequestHandler<GetReporteOtQuery, List<OtFila>>,
    IRequestHandler<GetOtValorizadosQuery, List<OtValorizadoFila>>,
    IRequestHandler<GetTiempoTareaQuery, List<TiempoTareaFila>>,
    IRequestHandler<GetHerramientasPendientesQuery, List<HerramientaPendienteFila>>,
    IRequestHandler<GetHorasTrabajadasQuery, List<HoraTrabajadaFila>>
{
    private readonly IUnitOfWork _uow;
    public ReportesOTHandlers(IUnitOfWork uow) => _uow = uow;

    internal static string Nom(string? nombres, string? paterno, string? materno = null)
        => $"{nombres} {paterno} {materno}".Replace("  ", " ").Trim();

    internal static (DateTime Desde, DateTime HastaExcl) Rango(DateTime d, DateTime h)
    {
        if (h.Date < d.Date) throw new InvalidOperationException("La fecha final no puede ser menor a la inicial.");
        return (d.Date, h.Date.AddDays(1));
    }

    internal static string EstadoOt(EstadoOrdenTrabajo e) => e switch
    {
        EstadoOrdenTrabajo.Pendiente => "Pendiente",
        EstadoOrdenTrabajo.EsperaAprobacion => "Espera aprobación",
        EstadoOrdenTrabajo.Aprobada => "Aprobada",
        EstadoOrdenTrabajo.EnProceso => "En proceso",
        EstadoOrdenTrabajo.Concluida => "Concluida",
        _ => e.ToString()
    };

    private static EstadoOrdenTrabajo? ParseEstado(string? v)
    {
        if (ReporteRules.EsTodos(v)) return null;
        if (Enum.TryParse<EstadoOrdenTrabajo>(v!.Trim(), true, out var e)) return e;
        throw new InvalidOperationException($"Estado de OT no válido: {v}.");
    }

    // ------------------------------------------------------------------ 1. programa diario
    public async Task<List<ProgramaDiarioFila>> Handle(GetProgramaDiarioQuery r, CancellationToken ct)
    {
        var planta = ReporteRules.Filtro(r.PlantaCode);
        var trab = ReporteRules.Filtro(r.ResponsableCode);
        var desde = r.Fecha.Date; var hasta = desde.AddDays(1);

        var q = _uow.Mantenimiento.Transacciones.OTResponsables.Query().AsNoTracking()
            .Where(x => x.FechaProceso >= desde && x.FechaProceso < hasta);
        if (planta != null) q = q.Where(x => x.PlantaCode == planta);
        if (trab != null) q = q.Where(x => x.TrabajadorCode == trab);

        var rows = await q.Select(x => new
        {
            x.PlantaCode, OtCode = x.OrdenTrabajoCode, Verbo = x.OrdenTrabajo.Actividad.VerboActividad.Name,
            Objeto = x.OrdenTrabajo.Actividad.ObjetoActividad.Name, FechaOt = x.OrdenTrabajo.FechaProceso,
            Scc = x.OrdenTrabajo.SubCentroCostoCode, SccName = x.OrdenTrabajo.SubCentroCosto != null ? x.OrdenTrabajo.SubCentroCosto.Name : "",
            Fecha = x.FechaProceso, x.TrabajadorCode, x.Responsable.FirstNames, x.Responsable.PaternalSurname, x.Responsable.MaternalSurname,
            x.TiempoProceso, EqCode = x.OrdenTrabajo.EquipoCode, EqName = x.OrdenTrabajo.Equipo.Name, x.OrdenTrabajo.Observaciones
        }).ToListAsync(ct);

        return rows.OrderBy(x => x.PlantaCode).ThenBy(x => x.OtCode).ThenBy(x => x.TrabajadorCode)
            .Select(x => new ProgramaDiarioFila(x.PlantaCode, x.OtCode, $"{x.Verbo} {x.Objeto}".Trim(), x.FechaOt,
                x.Scc ?? "", x.SccName, x.Fecha, x.TrabajadorCode, Nom(x.FirstNames, x.PaternalSurname, x.MaternalSurname),
                x.TiempoProceso, x.EqCode, x.EqName, x.Observaciones)).ToList();
    }

    // ------------------------------------------------------------------ 2. consulta OT
    public async Task<List<OtFila>> Handle(GetReporteOtQuery r, CancellationToken ct)
    {
        var (desde, hastaExcl) = Rango(r.FechaDesde, r.FechaHasta);
        var planta = ReporteRules.Filtro(r.PlantaCode);
        var resp = ReporteRules.Filtro(r.ResponsableCode);
        var estado = ParseEstado(r.Estado);
        var scc = ReporteRules.Filtro(r.SubCentroCostoCode);
        var pri = ReporteRules.Filtro(r.PrioridadCode);
        var opo = ReporteRules.Filtro(r.OportunidadCode);
        var tot = ReporteRules.Filtro(r.TipoOrdenCode);
        var eq = ReporteRules.EsTodos(r.Equipo) ? null : r.Equipo!.Trim().ToUpperInvariant();

        var q = _uow.Mantenimiento.Transacciones.OrdenesTrabajo.Query().AsNoTracking()
            .Where(x => x.FechaProceso >= desde && x.FechaProceso < hastaExcl);
        if (planta != null) q = q.Where(x => x.PlantaCode == planta);
        if (resp != null) q = q.Where(x => x.ResponsableCode == resp);
        if (estado != null) q = q.Where(x => x.Estado == estado);
        if (scc != null) q = q.Where(x => x.SubCentroCostoCode == scc);
        if (pri != null) q = q.Where(x => x.PrioridadCode == pri);
        if (opo != null) q = q.Where(x => x.OportunidadCode == opo);
        if (tot != null) q = q.Where(x => x.TipoOrdenCode == tot);
        if (eq != null) q = q.Where(x => x.EquipoCode.Contains(eq) || x.Equipo.Name.ToUpper().Contains(eq));

        var rows = await q.Select(x => new
        {
            x.PlantaCode, x.Code, x.Description, Verbo = x.Actividad.VerboActividad.Name, Objeto = x.Actividad.ObjetoActividad.Name,
            x.EquipoCode, EqName = x.Equipo.Name, x.SubCentroCostoCode,
            SccName = x.SubCentroCosto != null ? x.SubCentroCosto.Name : "", x.Estado, x.ResponsableCode,
            x.Responsable.FirstNames, x.Responsable.PaternalSurname, x.Responsable.MaternalSurname, x.FechaProceso
        }).ToListAsync(ct);

        return rows.OrderByDescending(x => x.FechaProceso).ThenBy(x => x.Code).ThenBy(x => x.EqName)
            .Select(x => new OtFila(x.PlantaCode, x.Code, x.Description, $"{x.Verbo} {x.Objeto}".Trim(), x.EquipoCode, x.EqName,
                x.SubCentroCostoCode ?? "", x.SccName, EstadoOt(x.Estado), x.ResponsableCode,
                Nom(x.FirstNames, x.PaternalSurname, x.MaternalSurname), x.FechaProceso)).ToList();
    }

    // ------------------------------------------------------------------ 3. OT valorizadas
    public async Task<List<OtValorizadoFila>> Handle(GetOtValorizadosQuery r, CancellationToken ct)
    {
        var (desde, hastaExcl) = Rango(r.FechaDesde, r.FechaHasta);
        var planta = ReporteRules.Filtro(r.PlantaCode);
        var estado = ParseEstado(r.Estado);
        var eq = ReporteRules.EsTodos(r.Equipo) ? null : r.Equipo!.Trim().ToUpperInvariant();

        IQueryable<Cepheus.Domain.Mantenimiento.Transacciones.OrdenTrabajo> Ots()
        {
            var q = _uow.Mantenimiento.Transacciones.OrdenesTrabajo.Query().AsNoTracking();
            if (planta != null) q = q.Where(x => x.PlantaCode == planta);
            if (estado != null) q = q.Where(x => x.Estado == estado);
            if (eq != null) q = q.Where(x => x.EquipoCode.Contains(eq) || x.Equipo.Name.ToUpper().Contains(eq));
            return q;
        }

        var mo = await _uow.Mantenimiento.Transacciones.OTResponsables.Query().AsNoTracking()
            .Where(a => a.FechaProceso >= desde && a.FechaProceso < hastaExcl && (planta == null || a.PlantaCode == planta))
            .Select(a => new { a.PlantaCode, a.OrdenTrabajoCode, a.FechaProceso, a.TrabajadorCode, a.Responsable.FirstNames,
                a.Responsable.PaternalSurname, a.TiempoProceso, a.Basico, a.CostoTotal }).ToListAsync(ct);
        var mat = await _uow.Mantenimiento.Transacciones.OTRMateriales.Query().AsNoTracking()
            .Where(a => a.FechaProceso >= desde && a.FechaProceso < hastaExcl && (planta == null || a.PlantaCode == planta))
            .Select(a => new { a.PlantaCode, a.OrdenTrabajoCode, a.FechaProceso, a.ArticuloCode, ArtName = a.Articulo.Name,
                a.Cantidad, a.CostoUnitario, a.CostoTotal }).ToListAsync(ct);
        var srv = await _uow.Logistica.Transacciones.OrdenServicioSalidaDetalles.Query().AsNoTracking()
            .Where(s => s.OrdenTrabajoCode != null
                        && s.Salida.Estado != EstadoOrdenServicioSalida.Anulado
                        && s.Salida.FechaEntrega >= desde && s.Salida.FechaEntrega < hastaExcl
                        && (planta == null || s.OrdenTrabajo!.PlantaCode == planta))
            .Select(s => new { PlantaOt = s.OrdenTrabajo!.PlantaCode, Ot = s.OrdenTrabajoCode!, s.Salida.FechaEntrega, s.ArticuloCode,
                ArtName = s.Articulo.Name, s.Glosa, s.Cantidad, s.Precio, s.Total }).ToListAsync(ct);

        var claves = mo.Select(a => (a.PlantaCode, a.OrdenTrabajoCode))
            .Concat(mat.Select(a => (a.PlantaCode, a.OrdenTrabajoCode)))
            .Concat(srv.Select(a => (a.PlantaOt, a.Ot))).ToHashSet();
        var salida = new List<OtValorizadoFila>();
        if (claves.Count == 0) return salida;
        var codigos = claves.Select(k => k.Item2).Distinct().ToList();

        var cabAll = await Ots().Where(x => codigos.Contains(x.Code))
            .Select(x => new
            {
                x.PlantaCode, x.Code, x.Description, x.FechaProceso, x.Estado, x.EquipoCode, EqName = x.Equipo.Name,
                x.Responsable.FirstNames, x.Responsable.PaternalSurname, x.Responsable.MaternalSurname,
                x.SubCentroCostoCode, SccName = x.SubCentroCosto != null ? x.SubCentroCosto.Name : "",
                Tipo = x.TipoOrden.Name, x.Turno
            }).ToListAsync(ct);
        var cab = cabAll.Where(c => claves.Contains((c.PlantaCode, c.Code))).ToList();

        foreach (var c in cab.OrderBy(c => c.PlantaCode).ThenBy(c => c.Code))
        {
            OtValorizadoFila F(string tipo, DateTime f, string det, decimal cant, decimal uni, decimal tot) => new(
                c.PlantaCode, c.Code, c.Description, c.FechaProceso, EstadoOt(c.Estado), c.EquipoCode, c.EqName,
                Nom(c.FirstNames, c.PaternalSurname, c.MaternalSurname), c.SubCentroCostoCode ?? "", c.SccName, c.Tipo,
                c.Turno.ToString(), tipo, f, det, cant, uni, tot);

            foreach (var a in mo.Where(a => a.PlantaCode == c.PlantaCode && a.OrdenTrabajoCode == c.Code).OrderBy(a => a.FechaProceso))
                salida.Add(F("Mano de obra", a.FechaProceso, $"{a.TrabajadorCode} {Nom(a.FirstNames, a.PaternalSurname)}", a.TiempoProceso, a.Basico, a.CostoTotal));
            foreach (var a in mat.Where(a => a.PlantaCode == c.PlantaCode && a.OrdenTrabajoCode == c.Code).OrderBy(a => a.FechaProceso))
                salida.Add(F("Material", a.FechaProceso, $"{a.ArticuloCode} {a.ArtName}", a.Cantidad, a.CostoUnitario, a.CostoTotal));
            foreach (var a in srv.Where(a => a.PlantaOt == c.PlantaCode && a.Ot == c.Code).OrderBy(a => a.FechaEntrega))
                salida.Add(F("Servicio", a.FechaEntrega, $"{a.ArticuloCode} {a.ArtName}".Trim() + (string.IsNullOrWhiteSpace(a.Glosa) ? "" : $" - {a.Glosa}"), a.Cantidad, a.Precio, a.Total));
        }
        return salida;
    }

    // ------------------------------------------------------------------ 4, 5, 6. tiempo de tarea
    public async Task<List<TiempoTareaFila>> Handle(GetTiempoTareaQuery r, CancellationToken ct)
    {
        var (desde, hastaExcl) = Rango(r.FechaDesde, r.FechaHasta);
        var planta = ReporteRules.Filtro(r.PlantaCode);
        var trab = ReporteRules.Filtro(r.TrabajadorCode);

        var q = _uow.Mantenimiento.Transacciones.OTResponsables.Query().AsNoTracking()
            .Where(x => x.FechaProceso >= desde && x.FechaProceso < hastaExcl);
        if (planta != null) q = q.Where(x => x.PlantaCode == planta);
        if (trab != null) q = q.Where(x => x.TrabajadorCode == trab);

        var rows = await q.Select(x => new
        {
            x.PlantaCode, x.OrdenTrabajoCode, x.TrabajadorCode, x.Responsable.FirstNames, x.Responsable.PaternalSurname,
            x.Responsable.MaternalSurname, x.FechaProceso, x.TiempoProceso, x.OrdenTrabajo.Description,
            Scc = x.OrdenTrabajo.SubCentroCostoCode, SccName = x.OrdenTrabajo.SubCentroCosto != null ? x.OrdenTrabajo.SubCentroCosto.Name : "",
            EqCode = x.OrdenTrabajo.EquipoCode, EqName = x.OrdenTrabajo.Equipo.Name
        }).ToListAsync(ct);

        return rows.OrderBy(x => x.TrabajadorCode).ThenBy(x => x.FechaProceso).ThenBy(x => x.OrdenTrabajoCode)
            .Select(x => new TiempoTareaFila(x.PlantaCode, x.OrdenTrabajoCode, x.TrabajadorCode,
                Nom(x.FirstNames, x.PaternalSurname, x.MaternalSurname), x.FechaProceso, x.TiempoProceso, x.Description,
                x.Scc ?? "", x.SccName, x.EqCode, x.EqName)).ToList();
    }

    // ------------------------------------------------------------------ 7. herramientas pendientes
    public async Task<List<HerramientaPendienteFila>> Handle(GetHerramientasPendientesQuery r, CancellationToken ct)
    {
        var planta = ReporteRules.Filtro(r.PlantaCode);
        var trab = ReporteRules.Filtro(r.TrabajadorCode);

        var q = _uow.Logistica.Transacciones.ValeMaquinas.Query().AsNoTracking()
            .Where(x => x.Estado == EstadoValeMaquina.Retirada && x.Vale.Estado != EstadoVale.Anulado);
        if (planta != null) q = q.Where(x => x.PlantaCode == planta);
        if (trab != null) q = q.Where(x => x.Vale.TrabajadorCode == trab);

        var rows = await q.Select(x => new
        {
            x.PlantaCode, x.ValeCode, x.MaquinaCode, MaqName = x.Maquina.Name, x.FechaProceso, x.Hora, x.Cantidad,
            x.Vale.TrabajadorCode, x.Vale.Trabajador.FirstNames, x.Vale.Trabajador.PaternalSurname,
            x.Vale.Trabajador.MaternalSurname, x.Vale.OrdenTrabajoCode
        }).ToListAsync(ct);

        return rows.OrderBy(x => x.PlantaCode).ThenByDescending(x => x.ValeCode)
            .Select(x => new HerramientaPendienteFila(x.PlantaCode, x.ValeCode, x.MaquinaCode, x.MaqName, x.FechaProceso, x.Hora,
                x.Cantidad, "Retirada", x.TrabajadorCode, Nom(x.FirstNames, x.PaternalSurname, x.MaternalSurname), x.OrdenTrabajoCode)).ToList();
    }

    // ------------------------------------------------------------------ 8. horas trabajadas
    public async Task<List<HoraTrabajadaFila>> Handle(GetHorasTrabajadasQuery r, CancellationToken ct)
    {
        var (desde, hastaExcl) = Rango(r.FechaDesde, r.FechaHasta);
        var planta = ReporteRules.Filtro(r.PlantaCode);
        var cc = ReporteRules.Filtro(r.CentroCostoCode);
        var scc = ReporteRules.Filtro(r.SubCentroCostoCode);
        var trab = ReporteRules.Filtro(r.TrabajadorCode);
        var area = ReporteRules.Filtro(r.AreaCode);

        var q = _uow.Mantenimiento.Transacciones.OTResponsables.Query().AsNoTracking()
            .Where(x => x.FechaProceso >= desde && x.FechaProceso < hastaExcl);
        if (planta != null) q = q.Where(x => x.PlantaCode == planta);
        if (trab != null) q = q.Where(x => x.TrabajadorCode == trab);
        if (scc != null) q = q.Where(x => x.OrdenTrabajo.SubCentroCostoCode == scc);
        if (cc != null) q = q.Where(x => x.OrdenTrabajo.SubCentroCosto != null && x.OrdenTrabajo.SubCentroCosto.CentroCostoCode == cc);

        var rows = await q.Select(x => new
        {
            x.PlantaCode, Cc = x.OrdenTrabajo.SubCentroCosto != null ? x.OrdenTrabajo.SubCentroCosto.CentroCostoCode : null,
            CcName = x.OrdenTrabajo.SubCentroCosto != null && x.OrdenTrabajo.SubCentroCosto.CentroCosto != null ? x.OrdenTrabajo.SubCentroCosto.CentroCosto.Name : "",
            Scc = x.OrdenTrabajo.SubCentroCostoCode, SccName = x.OrdenTrabajo.SubCentroCosto != null ? x.OrdenTrabajo.SubCentroCosto.Name : "",
            Ot = x.OrdenTrabajoCode, x.OrdenTrabajo.Description, x.FechaProceso, x.TrabajadorCode,
            x.Responsable.FirstNames, x.Responsable.PaternalSurname, x.Responsable.MaternalSurname,
            x.TiempoProceso, x.Basico, x.CostoTotal
        }).ToListAsync(ct);

        var codigos = rows.Select(x => x.TrabajadorCode).Distinct().ToList();
        var laborales = await _uow.Rrhh.Maestros.TrabajadorLaborals.Query().AsNoTracking()
            .Where(l => codigos.Contains(l.TrabajadorCode))
            .Select(l => new { l.Id, l.TrabajadorCode, l.AreaCode, AreaName = l.Area != null ? l.Area.Name : "" }).ToListAsync(ct);
        var areas = laborales.GroupBy(l => l.TrabajadorCode).ToDictionary(g => g.Key, g => g.OrderByDescending(l => l.Id).First());

        return rows.Select(x =>
            {
                areas.TryGetValue(x.TrabajadorCode, out var a);
                return new HoraTrabajadaFila(x.PlantaCode, x.Cc ?? "", x.CcName, x.Scc ?? "", x.SccName, x.Ot, x.Description,
                    x.FechaProceso, x.TrabajadorCode, Nom(x.FirstNames, x.PaternalSurname, x.MaternalSurname),
                    a?.AreaCode ?? "", a?.AreaName ?? "", x.TiempoProceso, x.Basico, x.CostoTotal);
            })
            .Where(f => area == null || f.AreaCode == area)
            .OrderBy(f => f.PlantaCode).ThenBy(f => f.CentroCostoCode).ThenBy(f => f.SubCentroCode).ThenBy(f => f.OtCode)
            .ThenBy(f => f.Fecha).ThenBy(f => f.TrabajadorCode).ToList();
    }
}
