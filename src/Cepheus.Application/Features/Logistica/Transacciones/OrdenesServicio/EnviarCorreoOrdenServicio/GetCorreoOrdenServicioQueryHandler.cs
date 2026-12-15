using System.Net.Mail;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.EnviarCorreoOrdenServicio
{
    public class GetCorreoOrdenServicioQueryHandler : IRequestHandler<GetCorreoOrdenServicioQuery, CorreoOrdenServicioPropuesta>
    {
        private readonly IUnitOfWork _uow;
        private readonly IReportSettings _report;
        private readonly ICurrentUserService _currentUser;

        public GetCorreoOrdenServicioQueryHandler(IUnitOfWork uow, IReportSettings report, ICurrentUserService currentUser)
        {
            _uow = uow;
            _report = report;
            _currentUser = currentUser;
        }

        public async Task<CorreoOrdenServicioPropuesta> Handle(GetCorreoOrdenServicioQuery request, CancellationToken ct)
        {
            var plantaCode = request.PlantaCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();

            var orden = await _uow.Logistica.Transacciones.OrdenesServicio.Query()
                .AsNoTracking()
                .Include(o => o.Proveedor)
                .FirstOrDefaultAsync(o => o.PlantaCode == plantaCode && o.Code == code, ct);

            if (orden is null)
            {
                throw new KeyNotFoundException($"La Orden de Servicio {plantaCode}/{code} no existe.");
            }

            var contactos = await _uow.Logistica.Maestros.ProveedorContactos.Query()
                .AsNoTracking()
                .Where(c => c.ProveedorCode == orden.ProveedorCode && c.IsActive && c.Email != null && c.Email != string.Empty)
                .OrderByDescending(c => c.IsPrimary)
                .ThenBy(c => c.Id)
                .Select(c => c.Email!)
                .ToListAsync(ct);

            var disponibles = contactos
                .Select(e => e.Trim())
                .Where(e => MailAddress.TryCreate(e, out _))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var empresa = _report.CompanyName;
            var proveedor = orden.Proveedor?.LegalName ?? orden.ProveedorCode;
            var firma = string.IsNullOrWhiteSpace(_currentUser.FullName) ? empresa : $"{_currentUser.FullName}\n{empresa}";

            var asunto = $"Orden de servicio N.º {orden.Code} - {empresa}";
            var cuerpo =
                $"Estimados señores de {proveedor}:\n\n" +
                $"Adjuntamos la Orden de Servicio N.º {orden.Code} para su atención.\n\n" +
                "Les agradeceremos confirmar la recepción de la presente y la fecha de ejecución del servicio.\n\n" +
                $"Atentamente,\n{firma}";

            return new CorreoOrdenServicioPropuesta(disponibles.FirstOrDefault() ?? string.Empty, asunto, cuerpo, disponibles);
        }
    }
}
