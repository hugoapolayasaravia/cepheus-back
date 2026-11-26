using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Mantenimiento.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesHorometro.GetListadoUnidadesHorometro
{
    public class GetListadoUnidadesHorometroQueryHandler
        : IRequestHandler<GetListadoUnidadesHorometroQuery, UnidadesHorometroListadoResponse>
    {
        public const int MaxFilas = 2000;
        private readonly IUnitOfWork _uow;

        public GetListadoUnidadesHorometroQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<UnidadesHorometroListadoResponse> Handle(
            GetListadoUnidadesHorometroQuery request, CancellationToken cancellationToken)
        {
            var fecha = request.Fecha.Date;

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

            var horometros = _uow.Mantenimiento.Transacciones.UnidadesHorometro.Query()
                .AsNoTracking()
                .Where(h => h.Fecha == fecha);

            var query =
                from s in unidades
                join h in horometros on s.Code equals h.SubCentroCostoCode into hj
                from h in hj.DefaultIfEmpty()
                select new UnidadHorometroListadoItem
                {
                    SubCentroCostoCode = s.Code,
                    SubCentroCostoName = s.Name,
                    IsActive = s.IsActive,
                    PlantaCode = h != null ? h.PlantaAfectadaCode : s.PlantaCode,
                    PlantaName = h != null ? h.PlantaAfectada.Name : s.Planta.Name,
                    Estado = h != null ? h.Estado : EstadoEquipo.Operativo,
                    Horometro = h != null ? h.Horometro : 0m,
                    EquipoCode = h != null ? h.EquipoCode : null,
                    EquipoName = h != null && h.Equipo != null ? h.Equipo.Name : null,
                    Registrado = h != null
                };

            if (request.Estado.HasValue)
            {
                var estado = request.Estado.Value;
                query = query.Where(x => x.Estado == estado);
            }

            var total = await query.CountAsync(cancellationToken);
            var registradas = await query.CountAsync(x => x.Registrado, cancellationToken);
            var items = await query
                .OrderBy(x => x.SubCentroCostoCode)
                .Take(MaxFilas)
                .ToListAsync(cancellationToken);

            return new UnidadesHorometroListadoResponse
            {
                Fecha = fecha,
                Total = total,
                Registradas = registradas,
                Truncado = total > items.Count,
                Items = items
            };
        }
    }
}
