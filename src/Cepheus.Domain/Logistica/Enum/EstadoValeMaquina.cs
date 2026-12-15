namespace Cepheus.Domain.Logistica.Enum;

/// <summary>
/// Estado de una máquina o herramienta prestada en un Vale de Salida.
/// Legacy: dbo.MValesDetMaq.Codigo_Est. El valor numérico es el código legacy.
///   Retirada = 25 (retiro: sale del almacén y está pendiente de devolución)
///   Devuelta = 14 (volvió al almacén)
/// </summary>
public enum EstadoValeMaquina
{
    Retirada = 25,
    Devuelta = 14
}
