using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using Cepheus.Domain.Contabilidad.Transacciones;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.AnexarDetraccionesChequeVario
{
    public record DetraccionLoteKey(string Year, string Period, string LotNumber);

    public record AnexarDetraccionesChequeVarioCommand(string Code, List<DetraccionLoteKey> Lotes) : IRequest<ChequeVarioResponse>;

    public class AnexarDetraccionesChequeVarioCommandValidator : AbstractValidator<AnexarDetraccionesChequeVarioCommand>
    {
        public AnexarDetraccionesChequeVarioCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(10);
            RuleFor(x => x.Lotes).NotEmpty().WithMessage("Seleccione al menos una detracción.");
            RuleForEach(x => x.Lotes).ChildRules(l =>
            {
                l.RuleFor(i => i.Year).NotEmpty().Length(4);
                l.RuleFor(i => i.Period).NotEmpty().Length(2);
                l.RuleFor(i => i.LotNumber).NotEmpty().Length(4);
            });
        }
    }

    /// <summary>
    /// Legacy ue_detracciones + COM_SP_ADD_DETRACCION_COM_CHE: anexa lotes de Detracción de Adquiriente al cheque vario.
    ///   - el cheque debe ser editable y no estar ya anexado a otra detracción (hay que quitar el detalle antes);
    ///   - los lotes no pueden estar anexados a otro cheque; tipo de cambio venta de la fecha del cheque y período abierto;
    ///   - se reemplazan las líneas del cheque por una línea por documento del lote que entra al depósito masivo
    ///     (IncludeInExport): cuenta por pagar 42/46 del asiento de provisión del documento, anexo = proveedor,
    ///     descripción = razón social del proveedor, importe = detracción del documento (soles), dólares = soles / TC;
    ///   - el lote queda con el código del cheque (Detraccion.ChequeCode).
    /// </summary>
    public class AnexarDetraccionesChequeVarioCommandHandler : IRequestHandler<AnexarDetraccionesChequeVarioCommand, ChequeVarioResponse>
    {
        private static readonly string[] CuentasPorPagar = { "42110101", "42110102", "46910101", "46910102" };
        private readonly IUnitOfWork _uow;

        public AnexarDetraccionesChequeVarioCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeVarioResponse> Handle(AnexarDetraccionesChequeVarioCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            var cheque = await _uow.Contabilidad.Transacciones.ChequesVarios.Query()
                .Include(c => c.Lineas)
                .FirstOrDefaultAsync(c => c.Code == code, cancellationToken)
                ?? throw new KeyNotFoundException($"Cheque {code} no encontrado.");

            ChequeVarioRules.EnsureEditable(cheque);

            if (await _uow.Contabilidad.Transacciones.Detracciones.Query().AnyAsync(d => d.ChequeCode == code, cancellationToken))
            {
                throw new InvalidOperationException(
                    "Esta operación está anexada a una o más detracciones, elimine el detalle para anexar...");
            }

            var claves = request.Lotes
                .Select(l => (Year: l.Year.Trim(), Period: l.Period.Trim(), Lot: l.LotNumber.Trim()))
                .Distinct().ToList();

            var lotes = new List<Detraccion>();
            foreach (var (year, period, lot) in claves)
            {
                var d = await _uow.Contabilidad.Transacciones.Detracciones.Query()
                    .FirstOrDefaultAsync(x => x.Year == year && x.Period == period && x.LotNumber == lot, cancellationToken)
                    ?? throw new KeyNotFoundException($"Detracción {year}{period}{lot} no encontrada.");
                if (!string.IsNullOrWhiteSpace(d.ChequeCode))
                {
                    throw new InvalidOperationException(
                        "Una o varios de los lotes seleccionados ya han sido anexados, verificar...");
                }

                lotes.Add(d);
            }

            // Legacy: tipo de cambio venta de la fecha del cheque y período contable abierto.
            var tc = await ChequeVarioRules.ResolverTipoCambioVentaAsync(_uow, cheque.FechaEmision, true, cancellationToken);
            await ChequeVarioRules.EnsurePeriodOpenAsync(_uow, cheque.FechaEmision, cancellationToken);

            var cuentas = await _uow.Contabilidad.Maestros.CuentasContables.Query().AsNoTracking()
                .Where(c => CuentasPorPagar.Contains(c.Code)).ToDictionaryAsync(c => c.Code, cancellationToken);

            var nuevas = new List<ChequeVarioLinea>();
            var item = 0;
            foreach (var lote in lotes)
            {
                var y = lote.Year;
                var p = lote.Period;
                var n = lote.LotNumber;
                var documentos = await _uow.Contabilidad.Transacciones.DetraccionDocumentos.Query().AsNoTracking()
                    .Where(d => d.Year == y && d.Period == p && d.LotNumber == n && d.IncludeInExport)
                    .OrderBy(d => d.ProveedorCode).ThenBy(d => d.ItemNumber)
                    .ThenBy(d => d.ComprobantePagoCode).ThenBy(d => d.NumeroDocumento)
                    .ToListAsync(cancellationToken);

                foreach (var dd in documentos)
                {
                    var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query().AsNoTracking()
                        .FirstOrDefaultAsync(x => x.ComprobantePagoCode == dd.ComprobantePagoCode
                                                  && x.NumeroDocumento == dd.NumeroDocumento
                                                  && x.ProveedorCode == dd.ProveedorCode, cancellationToken)
                        ?? throw new InvalidOperationException(
                            $"Documento {dd.ComprobantePagoCode} {dd.NumeroDocumento.Trim()} del proveedor {dd.ProveedorCode} no registrado.");

                    var asientoCode = (doc.AsientoProvisionCode ?? string.Empty).Trim();
                    if (asientoCode.Length != ChequeVarioRules.AsientoLength)
                    {
                        throw new InvalidOperationException(
                            $"El documento {doc.ComprobantePagoCode} {doc.NumeroDocumento.Trim()} no tiene asiento de provisión.");
                    }

                    var (anio, mes, tipo, numero) = AsientoContableRules.ParseCodigo(asientoCode);
                    var cuentaCode = await _uow.Contabilidad.Transacciones.AsientoContableDetalles.Query().AsNoTracking()
                        .Where(a => a.Anio == anio && a.Mes == mes && a.TipoAsientoCode == tipo && a.Numero == numero
                                    && CuentasPorPagar.Contains(a.CuentaContableCode))
                        .OrderBy(a => a.ItemNumber)
                        .Select(a => a.CuentaContableCode)
                        .FirstOrDefaultAsync(cancellationToken)
                        ?? throw new InvalidOperationException(
                            $"El asiento de provisión {asientoCode} del documento {doc.ComprobantePagoCode} {doc.NumeroDocumento.Trim()} " +
                            "no registra una cuenta por pagar (42110101, 42110102, 46910101, 46910102).");

                    var proveedor = await _uow.Logistica.Maestros.Proveedores.Query().AsNoTracking()
                        .Where(x => x.Code == doc.ProveedorCode).Select(x => x.LegalName)
                        .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

                    cuentas.TryGetValue(cuentaCode, out var cuenta);
                    var tipoAnexo = (cuenta?.TipoAnexoCode ?? string.Empty).Trim();
                    var conAnexo = tipoAnexo.Length == 3;
                    var descripcion = proveedor.Trim();
                    if (descripcion.Length == 0) descripcion = cuenta?.Name?.Trim() ?? cuentaCode;
                    if (descripcion.Length > 100) descripcion = descripcion[..100];

                    nuevas.Add(new ChequeVarioLinea
                    {
                        ChequeCode = cheque.Code,
                        Item = ++item,
                        CuentaContableCode = cuentaCode,
                        AnexoTipoCode = conAnexo ? tipoAnexo : null,
                        AnexoCode = conAnexo ? doc.ProveedorCode.Trim() : null,
                        Descripcion = descripcion,
                        Fecha = cheque.FechaEmision.Date,
                        MontoSol = dd.DetraccionSol,
                        MontoDol = Math.Round(dd.DetraccionSol / tc, 2, MidpointRounding.AwayFromZero),
                        TipoCambio = tc,
                        ComprobantePagoCode = doc.ComprobantePagoCode,
                        NumeroDocumento = doc.NumeroDocumento.Trim(),
                        ProveedorCode = doc.ProveedorCode.Trim()
                    });
                }
            }

            if (nuevas.Count == 0)
            {
                throw new InvalidOperationException(
                    "No se pudo ingresar datos en el cheque: los lotes no tienen documentos que entren al depósito masivo.");
            }

            foreach (var vieja in cheque.Lineas.ToList())
            {
                cheque.Lineas.Remove(vieja);
                _uow.Contabilidad.Transacciones.ChequeVarioLineas.Remove(vieja);
            }

            foreach (var nueva in nuevas)
            {
                cheque.Lineas.Add(nueva);
            }

            foreach (var lote in lotes)
            {
                lote.ChequeCode = cheque.Code;
            }

            ChequeVarioRules.Totalizar(cheque);

            await _uow.SaveChangesAsync(cancellationToken);
            _uow.ClearTracking();

            return (await ChequeVarioMapper.LoadAsync(_uow, code, cancellationToken))!;
        }
    }
}
