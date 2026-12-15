using Cepheus.Application.Features.Contabilidad.Transacciones.CajasChica.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.CajasChica.GenerarDocumentosCajaChica
{
    /// <summary>
    /// «Genera documentos» del legacy (ue_set_btn_crea_documentos): con la caja ya provisionada, crea los documentos de
    /// compra que falten (o hayan quedado sin asiento) con el asiento de provisión de la caja y luego los cancela.
    /// Como en el legacy (uf_glb_aprobacion) lo autoriza el supervisor del usuario con su clave.
    /// </summary>
    public record GenerarDocumentosCajaChicaCommand(string Code, string? ClaveSupervisor = null) : IRequest<CajaChicaResponse>;
}
