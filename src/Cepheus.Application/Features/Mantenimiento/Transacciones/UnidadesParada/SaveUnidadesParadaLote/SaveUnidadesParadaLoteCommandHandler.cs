using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Mantenimiento.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesParada.SaveUnidadesParadaLote
{
    public class SaveUnidadesParadaLoteCommandHandler
        : IRequestHandler<SaveUnidadesParadaLoteCommand, SaveUnidadesParadaLoteResult>
    {
        private readonly IUnitOfWork _uow;

        public SaveUnidadesParadaLoteCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SaveUnidadesParadaLoteResult> Handle(
            SaveUnidadesParadaLoteCommand request, CancellationToken cancellationToken)
        {
            var fecha = request.Fecha.Date;
            var repo = _uow.Mantenimiento.Transacciones.UnidadesParada;

            var codes = request.Items
                .Select(i => i.SubCentroCostoCode.Trim().ToUpperInvariant())
                .ToList();

            var existentes = await repo.Query()
                .AsNoTracking()
                .Where(x => x.Fecha == fecha && codes.Contains(x.SubCentroCostoCode))
                .ToDictionaryAsync(x => x.SubCentroCostoCode, cancellationToken);

            int insertados = 0, actualizados = 0, eliminados = 0;

            foreach (var item in request.Items)
            {
                var scc = item.SubCentroCostoCode.Trim().ToUpperInvariant();
                var planta = item.PlantaAfectadaCode.Trim().ToUpperInvariant();
                var falla = string.IsNullOrWhiteSpace(item.FallaCode)
                    ? null
                    : item.FallaCode.Trim().ToUpperInvariant();
                var hay = existentes.TryGetValue(scc, out var current);

                if (item.Horas == 0)
                {
                    if (hay)
                    {
                        repo.Remove(current!);
                        eliminados++;
                    }
                    continue;
                }

                if (hay)
                {
                    repo.Update(new UnidadParada
                    {
                        SubCentroCostoCode = scc,
                        Fecha = fecha,
                        Horas = item.Horas,
                        Estado = item.Estado,
                        PlantaAfectadaCode = planta,
                        FallaCode = falla,
                        CreatedAt = current!.CreatedAt,
                        CreatedBy = current.CreatedBy,
                        RowVersion = current.RowVersion
                    });
                    actualizados++;
                }
                else
                {
                    await repo.AddAsync(new UnidadParada
                    {
                        SubCentroCostoCode = scc,
                        Fecha = fecha,
                        Horas = item.Horas,
                        Estado = item.Estado,
                        PlantaAfectadaCode = planta,
                        FallaCode = falla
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
                    "Otro usuario modificó estas paradas mientras trabajaba. Vuelva a buscar e intente nuevamente.");
            }

            return new SaveUnidadesParadaLoteResult(insertados, actualizados, eliminados);
        }
    }
}
