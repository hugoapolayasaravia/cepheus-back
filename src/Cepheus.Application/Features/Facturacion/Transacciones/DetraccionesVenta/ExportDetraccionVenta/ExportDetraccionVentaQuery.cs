using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.ExportDetraccionVenta
{
    /// <summary>
    /// Exporta a Excel las facturas de un lote de detracción (legacy ue_set_btn_exp_excel de la ventana de depósito
    /// masivo de detracciones).
    /// </summary>
    public record ExportDetraccionVentaQuery(string Year, string LotNumber) : IRequest<ExportFileResponse>;
}
