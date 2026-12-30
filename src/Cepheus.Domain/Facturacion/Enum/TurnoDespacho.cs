namespace Cepheus.Domain.Facturacion.Enum
{
    /// <summary>
    /// Turno de despacho. Legacy: dbo.TTurno (M 05:00-13:00, T 13:01-23:00, N 23:01-04:59).
    /// Se guarda como un carácter (M, T, N).
    /// </summary>
    public enum TurnoDespacho
    {
        Manana = 'M',
        Tarde = 'T',
        Noche = 'N'
    }
}
