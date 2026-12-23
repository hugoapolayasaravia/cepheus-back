using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.VisarCotizacion;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.BloquearCotizacion
{
    /// <summary>
    /// Equivale a poner Ind_Modificable = 'N' en el sistema anterior («Se procederá a bloquear la Cotización para que sea aprobada»):
    /// bloquea, avisa por correo (ges_sp_Envia_email_cotizacion) y, solo en Pretensado con descuento 0 y metrado, aplica la
    /// aprobación automática (ue_aprobacion_automatica): estado 09, visado A, impresión autorizada, acción «APROBACION AUTOMATICA».
    /// </summary>
    public class BloquearCotizacionCommandHandler : IRequestHandler<BloquearCotizacionCommand, CotizacionResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _user;
        private readonly IEmailSender _email;

        public BloquearCotizacionCommandHandler(IUnitOfWork uow, ICurrentUserService user, IEmailSender email)
        {
            _uow = uow;
            _user = user;
            _email = email;
        }

        public async Task<CotizacionResponse> Handle(BloquearCotizacionCommand request, CancellationToken ct)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();

            var cot = await _uow.Facturacion.Transacciones.Cotizaciones.Query()
                .FirstOrDefaultAsync(c => c.NegocioCode == negocio && c.Year == request.Year
                                       && c.Month == request.Month && c.Code == code, ct)
                ?? throw new KeyNotFoundException($"Cotización {negocio}/{request.Year}/{request.Month}/{code} no encontrada.");

            if (cot.Status != EstadoCotizacion.Pendiente || !cot.IsEditable)
                throw new InvalidOperationException("Solo se puede bloquear una cotización Pendiente y modificable.");

            var tieneDetalle = await _uow.Facturacion.Transacciones.CotizacionesDetalle.Query()
                .AnyAsync(d => d.NegocioCode == negocio && d.Year == request.Year && d.Month == request.Month && d.Code == code, ct);
            var tieneMetrado = negocio == "PT" && await _uow.Facturacion.Transacciones.CotizacionesMetradoResumen.Query()
                .AnyAsync(r => r.NegocioCode == negocio && r.Year == request.Year && r.Month == request.Month && r.Code == code, ct);
            if (!tieneDetalle && !tieneMetrado)
                throw new InvalidOperationException("No se puede bloquear una cotización sin detalle ni metrado.");

            cot.IsEditable = false;
            var automatica = negocio == "PT" && cot.Discount == 0 && tieneMetrado;
            if (automatica)
            {
                cot.ApprovedBy = VisarCotizacionCommandHandler.Login(_user);
                cot.ApprovedAt = DateTime.UtcNow;
                cot.ApprovalIndicator = "A";
                cot.ApprovalNote = "APROBACIÓN AUTOMÁTICA";
                cot.Status = EstadoCotizacion.Aprobado;
                cot.IsPrinted = true;
            }
            await _uow.SaveChangesAsync(ct);

            if (automatica)
            {
                var vendedorEmail = await _uow.Facturacion.Maestros.Vendedores.Query().AsNoTracking()
                    .Where(v => v.Code == cot.VendedorCode).Select(v => v.Email).FirstOrDefaultAsync(ct);
                await CotizacionCorreo.EnviarVisadoAsync(_email, _user, cot, vendedorEmail, ct);
                await CotizacionAccionRegistrar.AgregarAsync(_uow, _user, negocio, request.Year, request.Month, code, CotizacionAccionRegistrar.AprobacionAutomatica, ct);
                await _uow.SaveChangesAsync(ct);
            }
            else
            {
                await CotizacionCorreo.EnviarTerminadaAsync(_email, _user, cot, ct);
            }

            return CotizacionMapper.Map(cot);
        }
    }
}
