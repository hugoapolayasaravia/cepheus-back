using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GenerarArchivoDetraccionVenta
{
    /// <summary>
    /// Genera el archivo de texto del depósito masivo (legacy ue_set_btn_crear). Un lote Pendiente pasa a Procesado;
    /// uno ya Procesado puede volver a generar el archivo.
    /// </summary>
    public record GenerarArchivoDetraccionVentaCommand(string Year, string LotNumber) : IRequest<ExportFileResponse>;
}
