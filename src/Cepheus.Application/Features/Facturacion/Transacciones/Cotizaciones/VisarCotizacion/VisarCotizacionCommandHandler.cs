using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.VisarCotizacion
{
    /// <summary>
    /// Visado (ue_correo / dw_13 «Aprobación por el Area de Ventas»). La cotización debe estar bloqueada (no modificable).
    ///  A: Aprobado → estado 09, no modificable, impresión autorizada.
    ///  O / R: devuelve la cotización (vuelve a Pendiente y modificable, impresión no autorizada); R exige observación.
    /// Luego envía el correo de respuesta y registra la acción «ENVIAR CORREO».
    /// </summary>
    public class VisarCotizacionCommandHandler : IRequestHandler<VisarCotizacionCommand, CotizacionResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _user;
        private readonly IEmailSender _email;

        public VisarCotizacionCommandHandler(IUnitOfWork uow, ICurrentUserService user, IEmailSender email)
        {
            _uow = uow;
            _user = user;
            _email = email;
        }

        public async Task<CotizacionResponse> Handle(VisarCotizacionCommand request, CancellationToken ct)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();
            var ind = (request.Indicator ?? "").Trim().ToUpperInvariant();

            if (ind != "A" && ind != "O" && ind != "R")
                throw new InvalidOperationException("Indicador no seleccionado (A = Aprobado, O = Observado, R = Rechazado).");
            if (ind == "R" && string.IsNullOrWhiteSpace(request.Note))
                throw new InvalidOperationException("Para rechazar ingrese la observación.");

            var cot = await _uow.Facturacion.Transacciones.Cotizaciones.Query()
                .FirstOrDefaultAsync(c => c.NegocioCode == negocio && c.Year == request.Year
                                       && c.Month == request.Month && c.Code == code, ct)
                ?? throw new KeyNotFoundException($"Cotización {negocio}/{request.Year}/{request.Month}/{code} no encontrada.");

            if (cot.Status != EstadoCotizacion.Pendiente)
                throw new InvalidOperationException("Solo se puede visar una cotización Pendiente.");
            if (cot.IsEditable)
                throw new InvalidOperationException("Imposible su ingreso. Para visar la cotización debe estar bloqueada (no modificable).");

            cot.ApprovedBy = Login(_user);
            cot.ApprovedAt = DateTime.UtcNow;
            cot.ApprovalIndicator = ind;
            cot.ApprovalNote = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

            if (ind == "A")
            {
                cot.Status = EstadoCotizacion.Aprobado;
                cot.IsEditable = false;
                cot.IsPrinted = true;
            }
            else
            {
                cot.Status = EstadoCotizacion.Pendiente;
                cot.IsEditable = true;
                cot.IsPrinted = false;
            }
            await _uow.SaveChangesAsync(ct);

            var vendedorEmail = await _uow.Facturacion.Maestros.Vendedores.Query().AsNoTracking()
                .Where(v => v.Code == cot.VendedorCode).Select(v => v.Email).FirstOrDefaultAsync(ct);
            if (await CotizacionCorreo.EnviarVisadoAsync(_email, _user, cot, vendedorEmail, ct))
            {
                await CotizacionAccionRegistrar.AgregarAsync(_uow, _user, negocio, request.Year, request.Month, code, CotizacionAccionRegistrar.EnviarCorreo, ct);
                await _uow.SaveChangesAsync(ct);
            }

            return CotizacionMapper.Map(cot);
        }

        internal static string Login(ICurrentUserService u)
        {
            var l = u.Login ?? u.FullName ?? "SISTEMA";
            return l.Length > 20 ? l[..20] : l;
        }
    }
}
