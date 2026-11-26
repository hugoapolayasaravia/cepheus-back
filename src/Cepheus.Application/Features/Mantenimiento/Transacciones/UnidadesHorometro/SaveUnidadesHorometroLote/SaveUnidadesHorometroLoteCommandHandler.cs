using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Mantenimiento.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesHorometro.SaveUnidadesHorometroLote
{
    public class SaveUnidadesHorometroLoteCommandHandler
        : IRequestHandler<SaveUnidadesHorometroLoteCommand, SaveUnidadesHorometroLoteResult>
    {
        private readonly IUnitOfWork _uow;

        public SaveUnidadesHorometroLoteCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SaveUnidadesHorometroLoteResult> Handle(
            SaveUnidadesHorometroLoteCommand request, CancellationToken cancellationToken)
        {
            var fecha = request.Fecha.Date;
            var repo = _uow.Mantenimiento.Transacciones.UnidadesHorometro;

            var codes = request.Items
                .Select(i => i.SubCentroCostoCode.Trim().ToUpperInvariant())
                .ToList();

            var existentes = await repo.Query()
                .AsNoTracking()
                .Where(x => x.Fecha == fecha && codes.Contains(x.SubCentroCostoCode))
                .ToDictionaryAsync(x => x.SubCentroCostoCode, cancellationToken);

            int insertados = 0, actualizados = 0;

            foreach (var item in request.Items)
            {
                var scc = item.SubCentroCostoCode.Trim().ToUpperInvariant();
                var planta = item.PlantaAfectadaCode.Trim().ToUpperInvariant();
                var equipo = string.IsNullOrWhiteSpace(item.EquipoCode)
                    ? null
                    : item.EquipoCode.Trim().ToUpperInvariant();

                if (existentes.TryGetValue(scc, out var current))
                {
                    repo.Update(new UnidadHorometro
                    {
                        SubCentroCostoCode = scc,
                        Fecha = fecha,
                        Horometro = item.Horometro,
                        Estado = item.Estado,
                        PlantaAfectadaCode = planta,
                        EquipoCode = equipo,
                        CreatedAt = current.CreatedAt,
                        CreatedBy = current.CreatedBy,
                        RowVersion = current.RowVersion
                    });
                    actualizados++;
                }
                else
                {
                    await repo.AddAsync(new UnidadHorometro
                    {
                        SubCentroCostoCode = scc,
                        Fecha = fecha,
                        Horometro = item.Horometro,
                        Estado = item.Estado,
                        PlantaAfectadaCode = planta,
                        EquipoCode = equipo
                    }, cancellationToken);
                    insertados++;
                }
            }

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "Otro usuario modificó estos horómetros mientras trabajaba. Vuelva a buscar e intente nuevamente.");
            }

            return new SaveUnidadesHorometroLoteResult(insertados, actualizados);
        }
    }
}
