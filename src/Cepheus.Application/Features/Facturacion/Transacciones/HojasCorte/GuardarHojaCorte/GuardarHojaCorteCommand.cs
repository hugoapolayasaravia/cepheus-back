using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.GuardarHojaCorte;

/// <summary>
/// Línea del guardado completo. Si trae ItemNumber es una línea existente (se modifica); si no lo trae es nueva
/// (el servidor le asigna el ítem). Las líneas existentes que no vengan en la lista se eliminan.
/// </summary>
public sealed class GuardarHojaCorteDetalleRequest : HojaCorteDetalleFields
{
    public string ProductoTipoCode { get; set; } = default!;
    public string ProductoCode { get; set; } = default!;
    public int? ItemNumber { get; set; }
}

/// <summary>Cabecera (mismos datos del PUT) + el conjunto completo de líneas de la hoja.</summary>
public sealed class GuardarHojaCorteRequest : HojaCorteHeaderRequest
{
    public DateTime Date { get; set; }

    /// <summary>false = bloquea la hoja (nadie puede modificarla).</summary>
    public bool IsModifiable { get; set; } = true;

    public List<GuardarHojaCorteDetalleRequest> Detalles { get; set; } = new();
}

public sealed record GuardarHojaCorteCommand(string Year, string Code, GuardarHojaCorteRequest Data)
    : IRequest<HojaCorteResponse>;
