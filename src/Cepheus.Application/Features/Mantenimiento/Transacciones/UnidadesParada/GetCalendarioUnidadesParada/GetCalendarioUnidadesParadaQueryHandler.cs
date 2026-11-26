using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesParada.GetCalendarioUnidadesParada
{
    public class GetCalendarioUnidadesParadaQueryHandler
        : IRequestHandler<GetCalendarioUnidadesParadaQuery, CalendarioUnidadesParadaResponse>
    {
        public const int MaxUnidades = 2000;
        private readonly IUnitOfWork _uow;

        public GetCalendarioUnidadesParadaQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<CalendarioUnidadesParadaResponse> Handle(
            GetCalendarioUnidadesParadaQuery request, CancellationToken cancellationToken)
        {
            var desde = request.FechaDesde.Date;
            var hasta = request.FechaHasta.Date;

            var unidades = _uow.Logistica.Maestros.SubCentrosCosto.Query().AsNoTracking().Where(s => s.IsUnit);

            if (!string.IsNullOrWhiteSpace(request.CentroCostoCode))
            {
                var cc = request.CentroCostoCode.Trim().ToUpper();
                unidades = unidades.Where(s => s.CentroCostoCode == cc);
            }

            if (!string.IsNullOrWhiteSpace(request.PlantaCode))
            {
                var plt = request.PlantaCode.Trim().ToUpper();
                unidades = unidades.Where(s => s.PlantaCode == plt);
            }

            var total = await unidades.CountAsync(cancellationToken);

            var lista = await unidades
                .OrderBy(s => s.Code)
                .Take(MaxUnidades)
                .Select(s => new CalendarioParadaUnidad
                {
                    SubCentroCostoCode = s.Code,
                    SubCentroCostoName = s.Name,
                    IsActive = s.IsActive,
                    PlantaCode = s.PlantaCode
                })
                .ToListAsync(cancellationToken);

            var codigos = lista.Select(u => u.SubCentroCostoCode).ToList();

            var registros = await _uow.Mantenimiento.Transacciones.UnidadesParada.Query()
                .AsNoTracking()
                .Where(p => p.Fecha >= desde && p.Fecha <= hasta && codigos.Contains(p.SubCentroCostoCode))
                .Select(p => new { p.SubCentroCostoCode, p.Fecha, p.Horas, p.Estado, p.FallaCode, p.PlantaAfectadaCode })
                .ToListAsync(cancellationToken);

            var porUnidad = registros.ToLookup(r => r.SubCentroCostoCode);
            foreach (var u in lista)
            {
                var propios = porUnidad[u.SubCentroCostoCode].OrderBy(r => r.Fecha).ToList();
                u.Dias = propios
                    .Select(r => new CalendarioParadaDia { Fecha = r.Fecha, Horas = r.Horas, Estado = r.Estado, FallaCode = r.FallaCode })
                    .ToList();
                if (propios.Count > 0) u.PlantaCode = propios[^1].PlantaAfectadaCode;
            }

            return new CalendarioUnidadesParadaResponse
            {
                FechaDesde = desde,
                FechaHasta = hasta,
                Total = total,
                Truncado = total > lista.Count,
                Unidades = lista
            };
        }
    }
}
