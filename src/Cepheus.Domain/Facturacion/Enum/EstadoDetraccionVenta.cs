namespace Cepheus.Domain.Facturacion.Enum
{
    /// <summary>
    /// Estado del lote de detracción de venta (legacy RDetraccion.Estado_lot, con los códigos de gs_pendiente /
    /// gs_procesado / gs_anulado): 01 Pendiente | 13 Procesado (ya se generó el archivo de texto) | 04 Anulado.
    /// El valor numérico del enum es el código legacy.
    /// </summary>
    public enum EstadoDetraccionVenta
    {
        Pendiente = 1,
        Anulado = 4,
        Procesado = 13,
    }
}
