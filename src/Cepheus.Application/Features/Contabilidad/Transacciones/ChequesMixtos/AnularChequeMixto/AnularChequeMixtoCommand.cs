using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using Cepheus.Domain.Contabilidad.Enum;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.AnularChequeMixto
{
    /// <summary>
    /// Anulación en tres niveles (legacy ue_set_btn_eli_bor), igual que Pagos a Proveedores:
    /// AnularOperacion (quita los documentos de compra y de venta devolviéndoles su saldo, anula asiento y libera cheque),
    /// AnularAsiento o LiberarCheque.
    /// </summary>
    public record AnularChequeMixtoCommand(
        string Code,
        bool AnularOperacion,
        bool AnularAsiento,
        bool LiberarCheque
    ) : IRequest<ChequeMixtoResponse>;

    public class AnularChequeMixtoCommandValidator : AbstractValidator<AnularChequeMixtoCommand>
    {
        public AnularChequeMixtoCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().WithMessage("El código de operación es obligatorio.");

            RuleFor(x => x)
                .Must(x => x.AnularOperacion || x.AnularAsiento || x.LiberarCheque)
                .WithMessage("Indique qué desea anular: la operación, el asiento o liberar el cheque.");
        }
    }

    public class AnularChequeMixtoCommandHandler : IRequestHandler<AnularChequeMixtoCommand, ChequeMixtoResponse>
    {
        private readonly IUnitOfWork _uow;

        public AnularChequeMixtoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeMixtoResponse> Handle(AnularChequeMixtoCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            try
            {
                await _uow.ExecuteInTransactionAsync(async ct =>
                {
                    await AnularAsync(code, request, ct);
                    return true;
                }, System.Data.IsolationLevel.ReadCommitted, cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El cheque o un documento fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            _uow.ClearTracking();
            return (await ChequeMixtoMapper.LoadAsync(_uow, code, cancellationToken))!;
        }

        private async Task AnularAsync(string code, AnularChequeMixtoCommand request, CancellationToken ct)
        {
            var pago = await _uow.Contabilidad.Transacciones.PagosProveedor.Query()
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.Code == code, ct)
                ?? throw new KeyNotFoundException($"Cheque {code} no encontrado.");

            PagoProveedorRules.EnsureTipo(pago, TipoPagoProveedor.Mixtos);

            if (pago.Estado == EstadoPagoProveedor.Anulado)
            {
                throw new InvalidOperationException("Cheque ya se encuentra Anulado ...");
            }

            var asientoCode = (pago.AsientoCancelacionCode ?? string.Empty).Trim();
            var tieneAsiento = asientoCode.Length == PagoProveedorRules.AsientoLength;

            var anularOperacion = request.AnularOperacion;
            var anularAsiento = request.AnularAsiento;
            var liberarCheque = request.LiberarCheque;

            if (anularOperacion)
            {
                anularAsiento = tieneAsiento;
                liberarCheque = true;
            }
            else
            {
                if (anularAsiento && !tieneAsiento)
                {
                    throw new InvalidOperationException("El cheque no tiene asiento de cancelación para anular.");
                }

                if (liberarCheque && tieneAsiento && !anularAsiento)
                {
                    throw new InvalidOperationException("Para liberar el cheque primero debe anular el asiento de cancelación.");
                }

                if (liberarCheque && string.IsNullOrWhiteSpace(pago.NumeroCheque))
                {
                    throw new InvalidOperationException("El cheque no tiene número para liberar.");
                }
            }

            var ventasAfectadas = new List<(string Tipo, string Numero, string? Planta)>();

            if (anularOperacion)
            {
                var lineas = pago.Detalles.ToList();
                var absPorDocumento = lineas
                    .GroupBy(l => PagoProveedorRecalculator.Key(l))
                    .ToDictionary(g => g.Key, g => g.Sum(l => Math.Abs(l.PagoSol)));

                foreach (var (key, abs) in absPorDocumento)
                {
                    var linea = lineas.First(l => PagoProveedorRecalculator.Key(l) == key);
                    var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                        .FirstOrDefaultAsync(d => d.ComprobantePagoCode == linea.ComprobantePagoCode
                                                  && d.NumeroDocumento == linea.NumeroDocumento
                                                  && d.ProveedorCode == linea.ProveedorCode, ct);

                    if (doc is not null)
                    {
                        PagoProveedorRecalculator.ApplyDocumentBalance(doc, abs, 0m, pago.FechaEmision);
                    }
                }

                foreach (var linea in lineas)
                {
                    pago.Detalles.Remove(linea);
                    _uow.Contabilidad.Transacciones.PagoProveedorDetalles.Remove(linea);
                }

                var ventas = await _uow.Facturacion.Transacciones.ChequesMixtosDocumentos.Query()
                    .Where(r => r.ChequeCode == code && r.ChequeType == ChequeMixtoRules.TipoVenta)
                    .ToListAsync(ct);

                foreach (var v in ventas)
                {
                    ventasAfectadas.Add((v.TypeCode.Trim(), v.DocumentNumber.Trim(), null));
                    _uow.Facturacion.Transacciones.ChequesMixtosDocumentos.Remove(v);
                }

                pago.PagoSol = 0;
                pago.PagoSolVenta = 0;
                pago.RetencionSol = 0;
                pago.TotalSol = 0;
                pago.Estado = EstadoPagoProveedor.Anulado;
                pago.FechaAnulacion = DateTime.UtcNow.Date;
            }

            if (anularAsiento && tieneAsiento)
            {
                await AsientoAnulacionService.AnularAsync(_uow, asientoCode, ct);

                pago.AsientoCancelacionCode = null;
                pago.ComprobanteCajaBancosImpreso = false;

                if (!anularOperacion)
                {
                    pago.Estado = EstadoPagoProveedor.Pendiente;
                }
            }

            if (liberarCheque)
            {
                pago.NumeroCheque = string.Empty;
            }

            if (!anularOperacion)
            {
                await ChequeMixtoRules.ResyncVentaHeaderAsync(_uow, pago, ct);
            }

            await _uow.SaveChangesAsync(ct);

            if (ventasAfectadas.Count > 0)
            {
                await ChequeMixtoRules.ActualizarDocumentosVentaAsync(
                    _uow, (pago.ClienteCode ?? string.Empty).Trim(), ventasAfectadas, pago.FechaEmision, ct);
                await _uow.SaveChangesAsync(ct);
            }
        }
    }
}
