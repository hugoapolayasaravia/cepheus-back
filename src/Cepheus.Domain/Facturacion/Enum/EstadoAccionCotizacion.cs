namespace Cepheus.Domain.Facturacion.Enum
{
    /// <summary>
    /// Estado de una acción de seguimiento de la cotización (CotizacionAcciones.codigo_est del legacy).
    /// Los valores coinciden con el catálogo de estados del legacy: 33 Generado, 20 Terminada.
    /// </summary>
    public enum EstadoAccionCotizacion
    {
        Generada = 33,
        Terminada = 20
    }
}
