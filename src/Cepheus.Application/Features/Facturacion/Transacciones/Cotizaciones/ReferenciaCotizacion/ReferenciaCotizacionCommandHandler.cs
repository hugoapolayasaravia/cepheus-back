using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.ReferenciaCotizacion
{
    public class ReferenciaCotizacionCommandHandler : IRequestHandler<ReferenciaCotizacionCommand, CotizacionResponse>
    {
        private static readonly Dictionary<string, string> SistemasLosa = new()
        {
            ["01"] = "ALITEC", ["02"] = "ARQUITECTURA", ["03"] = "BOSQUEJO", ["04"] = "CONV.", ["05"] = "FIRTH", ["06"] = "LOSA COLABORANTE",
            ["07"] = "LOSA MACIZA", ["08"] = "PRETENSA", ["09"] = "SIN PLANOS", ["10"] = "Doble sentido", ["11"] = "Losa Nervada", ["12"] = "Mixto", ["13"] = "PreLosa"
        };

        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _user;
        private readonly IEmailSender _email;

        public ReferenciaCotizacionCommandHandler(IUnitOfWork uow, ICurrentUserService user, IEmailSender email)
        {
            _uow = uow;
            _user = user;
            _email = email;
        }

        public async Task<CotizacionResponse> Handle(ReferenciaCotizacionCommand request, CancellationToken ct)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();
            if (negocio != "PT") throw new InvalidOperationException("Los datos referenciales solo aplican a Pretensado.");

            var cot = await _uow.Facturacion.Transacciones.Cotizaciones.Query()
                .FirstOrDefaultAsync(c => c.NegocioCode == negocio && c.Year == request.Year
                                       && c.Month == request.Month && c.Code == code, ct)
                ?? throw new KeyNotFoundException($"Cotización {negocio}/{request.Year}/{request.Month}/{code} no encontrada.");

            if (cot.Status == EstadoCotizacion.Anulado) throw new InvalidOperationException("La cotización está anulada.");
            if (cot.IsEditable) throw new InvalidOperationException("Modificable esta SI: termine (bloquee) la cotización antes de registrar los datos referenciales.");

            var tecnico = string.IsNullOrWhiteSpace(request.TecnicoCode) ? null : request.TecnicoCode.Trim().ToUpperInvariant();
            if (tecnico is not null && !await _uow.Facturacion.Maestros.Tecnicos.Query().AnyAsync(t => t.TrabajadorCode == tecnico, ct))
                throw new InvalidOperationException("El técnico indicado no existe.");

            cot.RefAddress = request.Address?.Trim();
            cot.RefContact = request.Contact?.Trim();
            cot.RefPhone = request.Phone?.Trim();
            cot.RefTecnicoCode = tecnico;
            cot.RefNote = request.Note?.Trim();
            cot.RefVisitDate = request.VisitDate;
            cot.RefProcessDate = DateTime.UtcNow;
            await _uow.SaveChangesAsync(ct);

            var vend = await _uow.Facturacion.Maestros.Vendedores.Query().AsNoTracking()
                .Where(v => v.Code == cot.VendedorCode).Select(v => new { v.Name, v.Email }).FirstOrDefaultAsync(ct);
            var alturas = await _uow.Facturacion.Transacciones.CotizacionesMetradoResumen.Query().AsNoTracking()
                .Where(r => r.NegocioCode == negocio && r.Year == request.Year && r.Month == request.Month && r.Code == code)
                .Select(r => r.AlturaLosaCode).Distinct().ToListAsync(ct);
            var nombresAltura = await _uow.Facturacion.Catalogos.AlturasLosa.Query().AsNoTracking()
                .Where(a => alturas.Contains(a.Code)).Select(a => a.Name).ToListAsync(ct);
            var sl = cot.SlabSystemCode is not null && SistemasLosa.TryGetValue(cot.SlabSystemCode, out var n) ? n : cot.SlabSystemCode;
            await CotizacionCorreo.EnviarReferenciaAsync(_email, _user, cot, vend?.Email, vend?.Name, tecnico, sl, string.Join(", ", nombresAltura), ct);

            return CotizacionMapper.Map(cot);
        }
    }
}
