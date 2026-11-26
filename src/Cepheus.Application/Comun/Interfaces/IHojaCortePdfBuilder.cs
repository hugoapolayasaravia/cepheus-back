using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.Common;

namespace Cepheus.Application.Comun.Interfaces
{
    /// <summary>Arma el PDF de una hoja de corte (el mismo reporte «Hoja de Corte» del sistema anterior). La implementación vive en Infrastructure.</summary>
    public interface IHojaCortePdfBuilder
    {
        byte[] Build(HojaCorteResponse hoja);
    }
}
