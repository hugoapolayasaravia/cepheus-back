using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.CreateDetraccionVenta
{
    /// <summary>
    /// Crea un lote (legacy ue_set_btn_agr_dw + ue_set_btn_grb_data): el número es el siguiente correlativo del año
    /// y, con <c>GenerateDocuments</c>, se cargan las facturas del rango y series indicados (ue_creadetalle).
    /// Al menos una de las dos series es obligatoria.
    /// </summary>
    public record CreateDetraccionVentaCommand(
        string Year,
        DateTime StartDate,
        DateTime EndDate,
        string? Series1,
        string? Series2,
        bool GenerateDocuments = true
    ) : IRequest<DetraccionVentaResponse>;
}
