using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Mantenimiento.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesParada.GetListadoUnidadesParada
{
    public class GetListadoUnidadesParadaQueryHandler
        : IRequestHandler<GetListadoUnidadesParadaQuery, UnidadesParadaListadoResponse>
    {
        public const int MaxFilas = 2000;
        private readonly IUnitOfWork _uow;

        public GetListadoUnidadesParadaQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<UnidadesParadaListadoResponse> Handle(
            GetListadoUnidadesParadaQuery request, CancellationToken cancellationToken)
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

            var paradas = _uow.Mantenimiento.Transacciones.UnidadesParada.Query()
                .AsNoTracking()
                .Where(p => p.Fecha == fecha);

            var query =
                from s in unidades
                join p in paradas on s.Code equals p.SubCentroCostoCode into pj
                from p in pj.DefaultIfEmpty()
                select new UnidadParadaListadoItem
                {
                    SubCentroCostoCode = s.Code,
                    SubCentroCostoName = s.Name,
                    IsActive = s.IsActive,
                    PlantaCode = p != null ? p.PlantaAfectadaCode : s.PlantaCode,
                    PlantaName = p != null ? p.PlantaAfectada.Name : s.Planta.Name,
                    Estado = p != null ? p.Estado : EstadoEquipo.Operativo,
                    Horas = p != null ? p.Horas : 0m,
                    FallaCode = p != null ? p.FallaCode : null,
                    FallaName = p != null && p.Falla != null ? p.Falla.Name : null,
                    Registrado = p != null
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

            return new UnidadesParadaListadoResponse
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
