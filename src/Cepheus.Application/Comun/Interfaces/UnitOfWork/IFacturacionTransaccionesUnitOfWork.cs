

using Cepheus.Domain.Facturacion.Transacciones;

namespace Cepheus.Application.Comun.Interfaces.UnitOfWork
{
    public interface IFacturacionTransaccionesUnitOfWork
    {

        IRepository<Cotizacion> Cotizaciones { get; }
        IRepository<CotizacionDetalle> CotizacionesDetalle { get; }
        IRepository<CotizacionNota> CotizacionesNotas { get; }
        IRepository<CotizacionAccion> CotizacionesAcciones { get; }
        IRepository<CotizacionMetradoResumen> CotizacionesMetradoResumen { get; }
        IRepository<CotizacionMetradoDetalle> CotizacionesMetradoDetalle { get; }

        IRepository<HojaCorte> HojasCorte { get; }
        IRepository<HojaCorteDetalle> HojasCorteDetalle { get; }

        IRepository<OrdenTrabajoVenta> OrdenesTrabajoVenta { get; }
        IRepository<OrdenTrabajoVentaDetalle> OrdenesTrabajoVentaDetalle { get; }
        IRepository<OrdenTrabajoVentaAprobacion> OrdenesTrabajoVentaAprobaciones { get; }
        IRepository<OrdenTrabajoVentaAprobacionAnulada> OrdenesTrabajoVentaAprobacionesAnuladas { get; }

        IRepository<ProgramacionConcreto> ProgramacionesConcreto { get; }
        IRepository<ProgramacionConcretoDetalle> ProgramacionesConcretoDetalle { get; }
        IRepository<GuiaRemisionVentaTiempos> GuiasRemisionVentaTiempos { get; }
        IRepository<ProgramacionConcretoTiemposBomba> ProgramacionesConcretoTiemposBomba { get; }
        IRepository<ProgramacionBomba> ProgramacionesBomba { get; }
        IRepository<OrdenTrabajoVentaSaldo> OrdenesTrabajoVentaSaldos { get; }

        IRepository<ProgramacionOtros> ProgramacionesOtros { get; }
        IRepository<ProgramacionOtrosDetalle> ProgramacionesOtrosDetalle { get; }

        IRepository<GuiaRemisionVenta> GuiasRemisionVenta { get; }
        IRepository<GuiaRemisionVentaDetalle> GuiasRemisionVentaDetalle { get; }

        IRepository<ComprobanteVenta> ComprobantesVenta { get; }
        IRepository<ComprobanteVentaDetalle> ComprobantesVentaDetalle { get; }

        IRepository<SolicitudNotaCredito> SolicitudesNotaCredito { get; }
        IRepository<SolicitudNotaCreditoDetalle> SolicitudesNotaCreditoDetalle { get; }
        IRepository<SolicitudNotaCreditoGuia> SolicitudesNotaCreditoGuias { get; }
        IRepository<SolicitudNotaCreditoArchivo> SolicitudesNotaCreditoArchivos { get; }
        IRepository<SolicitudNotaCreditoAprobacion> SolicitudesNotaCreditoAprobaciones { get; }

        IRepository<NotaCreditoVenta> NotasCreditoVenta { get; }
        IRepository<NotaCreditoVentaDetalle> NotasCreditoVentaDetalle { get; }
        IRepository<NotaDebitoVenta> NotasDebitoVenta { get; }
        IRepository<NotaDebitoVentaDetalle> NotasDebitoVentaDetalle { get; }
        IRepository<ChequeVenta> ChequesVenta { get; }
        IRepository<LetraVenta> LetrasVenta { get; }
        IRepository<CancelacionVenta> CancelacionesVenta { get; }
        IRepository<CancelacionVentaDetalle> CancelacionesVentaDetalle { get; }
        IRepository<ChequeMixtoDocumento> ChequesMixtosDocumentos { get; }
        IRepository<CobranzaDudosa> CobranzasDudosas { get; }
        IRepository<DetraccionVenta> DetraccionesVenta { get; }
        IRepository<DetraccionVentaDocumento> DetraccionesVentaDocumentos { get; }
    }
}