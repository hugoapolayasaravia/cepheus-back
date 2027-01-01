using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.Common;
using Cepheus.Domain.Facturacion.Catalogos;
using Cepheus.Domain.Facturacion.Transacciones;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.GuardarHojaCorte;

/// <summary>
/// Guarda la Hoja de Corte completa (cabecera + líneas) en una sola operación: o se graba todo o no se graba nada.
/// Reemplaza al guardado línea por línea, que podía dejar la hoja a medias si fallaba una línea.
/// </summary>
public sealed class GuardarHojaCorteCommandHandler : IRequestHandler<GuardarHojaCorteCommand, HojaCorteResponse>
{
    private readonly IUnitOfWork _uow;

    public GuardarHojaCorteCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<HojaCorteResponse> Handle(GuardarHojaCorteCommand request, CancellationToken ct)
    {
        var year = HojaCorteRules.Normalize(request.Year);
        var code = HojaCorteRules.NormalizeCode(request.Code);
        var data = request.Data;

        var hc = await HojaCorteReader.LoadForUpdateAsync(_uow, year, code, ct);
        HojaCorteRules.EnsureEditable(hc);

        await HojaCorteCabecera.ApplyAsync(_uow, hc, data, ct);

        if (TipoHojaCorteCodes.RequiresParent(hc.TipoHojaCorteCode) && hc.ParentCode is null)
        {
            throw new InvalidOperationException(
                "El tipo de Hoja de Corte indicado requiere una Hoja de Corte padre y esta hoja no la tiene.");
        }

        hc.Date = data.Date.Date;
        hc.IsModifiable = data.IsModifiable;

        // El próximo ítem de cada tipo se calcula sobre lo que había grabado (incluidas las líneas que se van a
        // quitar) para no repetir una llave que se elimina en esta misma operación.
        var siguiente = hc.Detalles
            .GroupBy(d => d.ProductoTipoCode)
            .ToDictionary(g => g.Key, g => g.Max(d => d.ItemNumber));

        var conservadas = new HashSet<HojaCorteDetalle>();
        var nuevas = new List<HojaCorteDetalle>();

        foreach (var d in data.Detalles)
        {
            var tipo = d.ProductoTipoCode.Trim();
            var producto = HojaCorteLineas.NormalizeProductoCode(d.ProductoCode);

            HojaCorteLineas.EnsureShape(tipo, d);
            var resuelta = await HojaCorteLineas.ResolverAsync(_uow, tipo, producto, d.UnitCode, ct);

            if (d.ItemNumber.HasValue)
            {
                var linea = hc.Detalles.FirstOrDefault(x =>
                        x.ProductoTipoCode == tipo && x.ProductoCode == producto && x.ItemNumber == d.ItemNumber.Value)
                    ?? throw new KeyNotFoundException(
                        $"La línea {tipo}/{producto} ítem {d.ItemNumber} no existe en la Hoja de Corte {year}/{code}.");

                if (!conservadas.Add(linea))
                {
                    throw new InvalidOperationException(
                        $"La línea {tipo}/{producto} ítem {d.ItemNumber} viene repetida.");
                }

                HojaCorteLineas.Fill(linea, tipo, resuelta.UnitCode, d);
            }
            else
            {
                siguiente[tipo] = siguiente.GetValueOrDefault(tipo) + 1;
                nuevas.Add(HojaCorteLineas.Build(hc, tipo, producto, siguiente[tipo], resuelta.UnitCode, d));
            }
        }

        foreach (var quitar in hc.Detalles.Where(x => !conservadas.Contains(x)).ToList())
        {
            hc.Detalles.Remove(quitar);
            _uow.Facturacion.Transacciones.HojasCorteDetalle.Remove(quitar);
        }

        foreach (var nueva in nuevas)
        {
            hc.Detalles.Add(nueva);
        }

        HojaCorteLineas.EnsureSet(hc);

        await HojaCorteReader.SaveAsync(_uow, ct);

        return await HojaCorteReader.GetAsync(_uow, year, code, ct);
    }
}
