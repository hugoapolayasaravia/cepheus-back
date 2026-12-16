using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using Cepheus.Application.Features.Facturacion.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.GetChequeMixtoVentasPendientes
{
    public record GetChequeMixtoVentasPendientesQuery(string ProveedorCode, string? ClienteCode = null) : IRequest<ChequeMixtoVentasPendientesResponse>;

    public class ChequeMixtoVentasPendientesResponse
    {
        public string? ClienteCode { get; set; }
        public string? ClienteName { get; set; }
        public List<DocumentoVentaPendienteResponse> Documentos { get; set; } = new();
    }

    public class DocumentoVentaPendienteResponse
    {
        public string ComprobantePagoCode { get; set; } = default!;
        public string? PlantaCode { get; set; }
        public string NumeroDocumento { get; set; } = default!;
        public DateTime FechaEmision { get; set; }

        /// <summary>Con el signo del legacy: factura, boleta y nota de débito negativos; nota de crédito positiva.</summary>
        public decimal TotalSol { get; set; }
        public decimal PendienteSol { get; set; }
        public decimal PagoSugeridoSol { get; set; }
        public string? AsientoProvisionCode { get; set; }
    }

    /// <summary>
    /// Legacy com_con_documentos_mixtos (parte 'V'): documentos de venta emitidos, por cobrar, con asiento de provisión y
    /// saldo pendiente del cliente que tiene el mismo RUC del proveedor. Solo soles.
    /// </summary>
    public class GetChequeMixtoVentasPendientesQueryHandler
        : IRequestHandler<GetChequeMixtoVentasPendientesQuery, ChequeMixtoVentasPendientesResponse>
    {
        private const int Facturado = 2;

        private readonly IUnitOfWork _uow;

        public GetChequeMixtoVentasPendientesQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeMixtoVentasPendientesResponse> Handle(
            GetChequeMixtoVentasPendientesQuery request, CancellationToken cancellationToken)
        {
            // Cheque de cliente: el cliente viene elegido; en el mixto se busca por el RUC del proveedor.
            var clienteElegido = request.ClienteCode?.Trim().ToUpperInvariant();
            string? ruc;
            if (!string.IsNullOrEmpty(clienteElegido))
            {
                ruc = null;
            }
            else
            {
                var prvCode = request.ProveedorCode.Trim().ToUpperInvariant();
                var proveedor = await _uow.Logistica.Maestros.Proveedores.Query().AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Code == prvCode, cancellationToken)
                    ?? throw new KeyNotFoundException($"Proveedor {prvCode} no encontrado.");
                ruc = proveedor.DocumentNumber?.Trim();
            }

            var cliente = string.IsNullOrEmpty(clienteElegido) && string.IsNullOrEmpty(ruc)
                ? null
                : await _uow.Facturacion.Maestros.Clientes.Query().AsNoTracking()
                    .Where(c => !string.IsNullOrEmpty(clienteElegido) ? c.Code == clienteElegido : c.DocumentNumber == ruc)
                    .OrderBy(c => c.Code)
                    .Select(c => new { c.Code, c.Name })
                    .FirstOrDefaultAsync(cancellationToken);

            var response = new ChequeMixtoVentasPendientesResponse
            {
                ClienteCode = cliente?.Code,
                ClienteName = cliente?.Name
            };

            if (cliente is null)
            {
                return response;
            }

            var cli = cliente.Code;
            var t = _uow.Facturacion.Transacciones;
            var lista = new List<DocumentoVentaPendienteResponse>();

            var comprobantes = await t.ComprobantesVenta.Query().AsNoTracking()
                .Where(c => c.ClienteCode == cli
                            && (c.TypeCode == CobranzaTipoDocumento.Factura || c.TypeCode == CobranzaTipoDocumento.Boleta)
                            && c.CurrencyCode == CobranzaRules.Moneda
                            && (int)c.Status == Facturado && c.IsPrinted && c.PendingAmount > 0
                            && c.ProvisionEntry != null && c.ProvisionEntry != ""
                            && (c.CashDocument == null || c.CashDocument == ""))
                .Select(c => new { c.TypeCode, c.PlantCode, c.Number, c.IssueDate, c.TotalAmount, c.PendingAmount, c.ProvisionEntry })
                .ToListAsync(cancellationToken);

            lista.AddRange(comprobantes.Select(c => Map(c.TypeCode, c.PlantCode, c.Number, c.IssueDate, c.TotalAmount, c.PendingAmount, c.ProvisionEntry)));

            var creditos = await t.NotasCreditoVenta.Query().AsNoTracking()
                .Where(n => n.ClienteCode == cli && n.MonedaCode == CobranzaRules.Moneda
                            && (int)n.Status == Facturado && n.IsPrinted && n.PendingAmount > 0
                            && n.ProvisionEntryNumber != null && n.ProvisionEntryNumber != ""
                            && (n.CashDocument == null || n.CashDocument == ""))
                .Select(n => new { n.PlantaCode, n.Number, n.IssueDate, n.TotalAmount, n.PendingAmount, n.ProvisionEntryNumber })
                .ToListAsync(cancellationToken);

            lista.AddRange(creditos.Select(n => Map(CobranzaTipoDocumento.NotaCredito, n.PlantaCode, n.Number, n.IssueDate, n.TotalAmount, n.PendingAmount, n.ProvisionEntryNumber)));

            // Legacy: la nota de débito figura con tipo 07 en el SP; aquí conserva su tipo real (08).
            var debitos = await t.NotasDebitoVenta.Query().AsNoTracking()
                .Where(n => n.ClienteCode == cli && n.MonedaCode == CobranzaRules.Moneda
                            && (int)n.Status == Facturado && n.IsPrinted && n.PendingAmount > 0
                            && n.ProvisionEntryNumber != null && n.ProvisionEntryNumber != "")
                .Select(n => new { n.PlantaCode, n.Number, n.IssueDate, n.TotalAmount, n.PendingAmount, n.ProvisionEntryNumber })
                .ToListAsync(cancellationToken);

            lista.AddRange(debitos.Select(n => Map(CobranzaTipoDocumento.NotaDebito, n.PlantaCode, n.Number, n.IssueDate, n.TotalAmount, n.PendingAmount, n.ProvisionEntryNumber)));

            response.Documentos = lista
                .OrderBy(d => d.FechaEmision).ThenBy(d => d.ComprobantePagoCode).ThenBy(d => d.NumeroDocumento)
                .ToList();

            return response;
        }

        private static DocumentoVentaPendienteResponse Map(
            string tipo, string? planta, string numero, DateTime fecha, decimal total, decimal pendiente, string? provision)
        {
            var sign = ChequeMixtoRules.Sign(tipo);
            return new DocumentoVentaPendienteResponse
            {
                ComprobantePagoCode = tipo.Trim(),
                PlantaCode = planta?.Trim(),
                NumeroDocumento = numero.Trim(),
                FechaEmision = fecha,
                TotalSol = sign * total,
                PendienteSol = sign * pendiente,
                PagoSugeridoSol = sign * pendiente,
                AsientoProvisionCode = provision?.Trim()
            };
        }
    }
}
