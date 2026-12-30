namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common
{
    /// <summary>Campos de cabecera comunes a crear y editar un Cheque Vario.</summary>
    public interface IChequeVarioCabecera
    {
        DateTime FechaEmision { get; }
        string MonedaCode { get; }
        string BancoCode { get; }
        string CuentaBancariaNumero { get; }
        string? NumeroCheque { get; }
        string NumeroControl { get; }
        string PlantaCode { get; }
        string? PagarA { get; }
        string? Glosa { get; }
    }
}
