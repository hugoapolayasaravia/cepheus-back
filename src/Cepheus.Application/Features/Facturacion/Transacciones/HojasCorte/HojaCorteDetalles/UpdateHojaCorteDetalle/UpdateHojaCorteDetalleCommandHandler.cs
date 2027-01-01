using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.HojaCorteDetalles.UpdateHojaCorteDetalle;

public sealed class UpdateHojaCorteDetalleCommandHandler
    : IRequestHandler<UpdateHojaCorteDetalleCommand, HojaCorteResponse>
{
    private readonly IUnitOfWork _uow;

    public UpdateHojaCorteDetalleCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<HojaCorteResponse> Handle(UpdateHojaCorteDetalleCommand request, CancellationToken ct)
    {
        var year = HojaCorteRules.Normalize(request.Year);
        var code = HojaCorteRules.NormalizeCode(request.Code);
        var tipo = request.ProductoTipoCode.Trim();
        var producto = HojaCorteLineas.NormalizeProductoCode(request.ProductoCode);

        var hc = await HojaCorteReader.LoadForUpdateAsync(_uow, year, code, ct);
        HojaCorteRules.EnsureEditable(hc);

        var linea = hc.Detalles.FirstOrDefault(d =>
                d.ProductoTipoCode == tipo && d.ProductoCode == producto && d.ItemNumber == request.ItemNumber)
            ?? throw new KeyNotFoundException(
                $"La línea {tipo}/{producto} ítem {request.ItemNumber} no existe en la Hoja de Corte {year}/{code}.");

        HojaCorteLineas.EnsureShape(tipo, request.Data);

        var resuelta = await HojaCorteLineas.ResolverAsync(_uow, tipo, producto, request.Data.UnitCode, ct);

        HojaCorteLineas.Fill(linea, tipo, resuelta.UnitCode, request.Data);

        HojaCorteLineas.EnsureSet(hc);

        await HojaCorteReader.SaveAsync(_uow, ct);

        return await HojaCorteReader.GetAsync(_uow, year, code, ct);
    }
}
