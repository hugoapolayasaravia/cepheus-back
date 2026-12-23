using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.VisarCotizacion;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.ObservaCotizacion
{
    public class ObservaCotizacionCommandHandler : IRequestHandler<ObservaCotizacionCommand, CotizacionResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _user;
        private readonly IEmailSender _email;

        public ObservaCotizacionCommandHandler(IUnitOfWork uow, ICurrentUserService user, IEmailSender email)
        {
            _uow = uow;
            _user = user;
            _email = email;
        }

        public async Task<CotizacionResponse> Handle(ObservaCotizacionCommand request, CancellationToken ct)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();
            if (negocio != "PT") throw new InvalidOperationException("La observación solo aplica a Pretensado.");

            var cot = await _uow.Facturacion.Transacciones.Cotizaciones.Query()
                .FirstOrDefaultAsync(c => c.NegocioCode == negocio && c.Year == request.Year
                                       && c.Month == request.Month && c.Code == code, ct)
                ?? throw new KeyNotFoundException($"Cotización {negocio}/{request.Year}/{request.Month}/{code} no encontrada.");

            if (cot.Status != EstadoCotizacion.Pendiente) throw new InvalidOperationException("La cotización no está Pendiente.");
            if (!cot.IsEditable) throw new InvalidOperationException("Modificable esta NO: desbloquee la cotización para registrar la observación.");

            if (request.Reiniciar)
            {
                if (cot.ParalyzedBy is null || cot.AbsolvedBy is null || cot.ResumedBy is null)
                    throw new InvalidOperationException("Solo se puede reiniciar cuando las tres etapas están completas.");
                cot.ParalyzedBy = cot.AbsolvedBy = cot.ResumedBy = null;
                cot.ParalyzedAt = cot.AbsolvedAt = cot.ResumedAt = null;
                cot.ParalyzedNote = cot.AbsolvedNote = cot.ResumedNote = null;
                await _uow.SaveChangesAsync(ct);
                return CotizacionMapper.Map(cot);
            }

            if (string.IsNullOrWhiteSpace(request.Note)) throw new InvalidOperationException("Observación no ingresada.");
            var nota = request.Note.Trim();
            var login = VisarCotizacionCommandHandler.Login(_user);
            var ahora = DateTime.UtcNow;
            int etapa;
            if (cot.ParalyzedBy is null) { cot.ParalyzedBy = login; cot.ParalyzedAt = ahora; cot.ParalyzedNote = nota; etapa = 1; }
            else if (cot.AbsolvedBy is null) { cot.AbsolvedBy = login; cot.AbsolvedAt = ahora; cot.AbsolvedNote = nota; etapa = 2; }
            else if (cot.ResumedBy is null) { cot.ResumedBy = login; cot.ResumedAt = ahora; cot.ResumedNote = nota; etapa = 3; }
            else throw new InvalidOperationException("Las tres etapas ya están completas. Reinicie el ciclo para registrar otra observación.");
            await _uow.SaveChangesAsync(ct);

            var vendedorNombre = await _uow.Facturacion.Maestros.Vendedores.Query().AsNoTracking()
                .Where(v => v.Code == cot.VendedorCode).Select(v => v.Name).FirstOrDefaultAsync(ct);
            await CotizacionCorreo.EnviarObservaAsync(_email, _user, cot, etapa, vendedorNombre, ct);
            return CotizacionMapper.Map(cot);
        }
    }
}
