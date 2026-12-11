using System.Net.Mail;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.Common;
using Cepheus.Domain.Logistica.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.EnviarCorreoOrdenCompra
{
    public class GetCorreoOrdenCompraQueryHandler : IRequestHandler<GetCorreoOrdenCompraQuery, CorreoOrdenCompraPropuesta>
    {
        private readonly IUnitOfWork _uow;
        private readonly IReportSettings _report;
        private readonly ICurrentUserService _currentUser;

        public GetCorreoOrdenCompraQueryHandler(IUnitOfWork uow, IReportSettings report, ICurrentUserService currentUser)
        {
            _uow = uow;
            _report = report;
            _currentUser = currentUser;
        }

        public async Task<CorreoOrdenCompraPropuesta> Handle(GetCorreoOrdenCompraQuery request, CancellationToken ct)
        {
            var plantaCode = request.PlantaCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();

            var orden = await _uow.Logistica.Transacciones.OrdenesCompra.Query()
                .AsNoTracking()
                .Include(o => o.Proveedor)
                .FirstOrDefaultAsync(o => o.PlantaCode == plantaCode && o.Code == code, ct);

            if (orden is null)
            {
                throw new KeyNotFoundException($"Orden de Compra {plantaCode}/{code} no encontrada.");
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

            var asunto = $"Orden de compra N.º {orden.Code} - {empresa}";
            var cuerpo =
                $"Estimados señores de {proveedor}:\n\n" +
                $"Adjuntamos la Orden de Compra N.º {orden.Code} para su atención, con fecha de entrega {orden.FechaEntrega:dd/MM/yyyy}.\n\n" +
                "Les agradeceremos confirmar la recepción de la presente y la fecha de entrega.\n\n" +
                $"Atentamente,\n{firma}";

            return new CorreoOrdenCompraPropuesta(disponibles.FirstOrDefault() ?? string.Empty, asunto, cuerpo, disponibles);
        }
    }
}
