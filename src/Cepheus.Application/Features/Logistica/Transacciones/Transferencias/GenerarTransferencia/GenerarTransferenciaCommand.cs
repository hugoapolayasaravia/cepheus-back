using Cepheus.Application.Features.Logistica.Transacciones.NotaIngresos.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.Transferencias.GenerarTransferencia;

/// <summary>
/// Recibe en el almacén destino un vale de transferencia: genera la Nota de Ingreso (procesada), suma el stock del
/// destino, resta el del origen y deja el vale procesado, todo en una sola transacción.
/// FechaEmision es opcional: por defecto la fecha de recepción (como la pantalla del legacy).
/// Items: números de ítem del vale que se reciben (el usuario elige qué artículos procesar); null o vacío = todas las
/// líneas pendientes. Como en el legacy, el vale queda Procesado en la primera recepción (los artículos no elegidos no se transfieren).
/// </summary>
public sealed record GenerarTransferenciaCommand(
    string PlantaDestinoCode,
    string PlantaOrigenCode,
    string ValeCode,
    DateTime FechaRecepcion,
    DateTime? FechaEmision,
    IReadOnlyList<int>? Items = null) : IRequest<NotaIngresoResponse>;
