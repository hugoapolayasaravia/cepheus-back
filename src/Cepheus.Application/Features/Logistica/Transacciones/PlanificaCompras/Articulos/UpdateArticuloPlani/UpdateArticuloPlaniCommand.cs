using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Articulos.UpdateArticuloPlani;

/// <summary>
/// Parámetros que define el planificador para un artículo en una planta: stock mínimo y máximo (se guardan en el stock
/// de la planta, que es de donde los lee el motor), stock de seguridad fijo, lote y múltiplo de compra.
/// Stock de seguridad = 0 usa el colchón %; lote = 0 y múltiplo = 0 significan sin lote ni múltiplo.
/// </summary>
public sealed record UpdateArticuloPlaniCommand(
    string PlantaCode,
    string ArticuloCode,
    decimal StockMinimo,
    decimal StockMaximo,
    decimal StockSeguridad,
    decimal LoteCompra,
    decimal MultiploCompra) : IRequest<PlaniMensajeResponse>;
