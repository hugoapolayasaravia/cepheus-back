using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesHorometro.GetCalendarioUnidadesHorometro
{
    public class GetCalendarioUnidadesHorometroQueryHandler
        : IRequestHandler<GetCalendarioUnidadesHorometroQuery, CalendarioUnidadesHorometroResponse>
    {
        public const int MaxUnidades = 2000;
        private readonly IUnitOfWork _uow;

        public GetCalendarioUnidadesHorometroQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<CalendarioUnidadesHorometroResponse> Handle(
            GetCalendarioUnidadesHorometroQuery request, CancellationToken cancellationToken)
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
                .Select(s => new CalendarioHorometroUnidad
                {
                    SubCentroCostoCode = s.Code,
                    SubCentroCostoName = s.Name,
                    IsActive = s.IsActive,
                    PlantaCode = s.PlantaCode
                })
                .ToListAsync(cancellationToken);

            var codigos = lista.Select(u => u.SubCentroCostoCode).ToList();

            var registros = await _uow.Mantenimiento.Transacciones.UnidadesHorometro.Query()
                .AsNoTracking()
                .Where(h => h.Fecha >= desde && h.Fecha <= hasta && codigos.Contains(h.SubCentroCostoCode))
                .Select(h => new { h.SubCentroCostoCode, h.Fecha, h.Horometro, h.Estado, h.PlantaAfectadaCode })
                .ToListAsync(cancellationToken);

            var porUnidad = registros.ToLookup(r => r.SubCentroCostoCode);
            foreach (var u in lista)
            {
                u.Dias = porUnidad[u.SubCentroCostoCode]
                    .OrderBy(r => r.Fecha)
                    .Select(r => new CalendarioHorometroDia { Fecha = r.Fecha, Horometro = r.Horometro, Estado = r.Estado })
                    .ToList();
                var ultimo = porUnidad[u.SubCentroCostoCode].OrderByDescending(r => r.Fecha).FirstOrDefault();
                if (ultimo is not null) u.PlantaCode = ultimo.PlantaAfectadaCode;
            }

            return new CalendarioUnidadesHorometroResponse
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
