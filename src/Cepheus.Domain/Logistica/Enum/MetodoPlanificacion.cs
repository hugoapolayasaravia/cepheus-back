namespace Cepheus.Domain.Logistica.Enum;

/// <summary>
/// Método de planificación de reposición de un artículo. Se guarda en Articulo.PlanCode (legacy MArticulos.Codigo_Pla).
///   CPM: consumo promedio mensual (punto de pedido = consumo diario x lead time + colchón).
///   STM: stock mínimo (dispara cuando el stock previsto toca el mínimo).
///   SIC: control estadístico (stock de seguridad con variabilidad del consumo y del lead time).
/// </summary>
public enum MetodoPlanificacion
{
    CPM,
    STM,
    SIC
}
