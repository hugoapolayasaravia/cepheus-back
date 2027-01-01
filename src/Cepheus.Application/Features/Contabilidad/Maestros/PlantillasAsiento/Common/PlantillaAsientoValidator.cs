using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Contabilidad.Enum;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Maestros.PlantillasAsiento.Common
{
    public abstract class PlantillaAsientoValidator<T> : AbstractValidator<T>
        where T : IPlantillaAsientoCabecera
    {
        private static readonly ConceptoAsiento[] ConceptosProvision =
        {
            ConceptoAsiento.TotalDocumento, ConceptoAsiento.DetalleDocumento, ConceptoAsiento.Igv,
            ConceptoAsiento.IgvExterior, ConceptoAsiento.Renta, ConceptoAsiento.Fonavi,
            ConceptoAsiento.NoGravable, ConceptoAsiento.Servicio
        };

        private static readonly ConceptoAsiento[] ConceptosReversionCajaChica =
{
            ConceptoAsiento.TotalDocumento
        };

        private static readonly ConceptoAsiento[] ConceptosTransferencia =
        {
            ConceptoAsiento.MontoNotaIngreso, ConceptoAsiento.NetoNotaIngreso
        };

        private static readonly ConceptoAsiento[] ConceptosProvisionVenta =
        {
            ConceptoAsiento.TotalDocumento, ConceptoAsiento.DetalleDocumento, ConceptoAsiento.Igv
        };

        private static readonly ConceptoAsiento[] ConceptosCancelacionProveedor =
        {
            ConceptoAsiento.PagoDocumento, ConceptoAsiento.PagoRetencion, ConceptoAsiento.PagoTotal
        };

        // Diferencia de cambio del pago a proveedores (cheques varios): líneas opcionales de cuenta fija,
        // ganancia al Haber y pérdida al Debe (legacy fc_genasicanprvvar: 77610101 / 96110103).
        private static readonly ConceptoAsiento[] ConceptosPermitidosCancelacionProveedor =
        {
            ConceptoAsiento.PagoDocumento, ConceptoAsiento.PagoRetencion, ConceptoAsiento.PagoTotal,
            ConceptoAsiento.DiferenciaCambioGanancia, ConceptoAsiento.DiferenciaCambioPerdida
        };

        private static readonly ConceptoAsiento[] ConceptosCancelacionVenta =
        {
            ConceptoAsiento.DetalleDocumento, ConceptoAsiento.PagoRecibido, ConceptoAsiento.CobranzaDudosa,
            ConceptoAsiento.DiferenciaCambioGanancia, ConceptoAsiento.DiferenciaCambioPerdida
        };

        private static readonly ConceptoAsiento[] ConceptosCanjeCobranzaDudosa =
        {
            ConceptoAsiento.DetalleDocumento, ConceptoAsiento.CobranzaDudosa,
            ConceptoAsiento.DiferenciaCambioGanancia, ConceptoAsiento.DiferenciaCambioPerdida
        };

        private static readonly ConceptoAsiento[] ConceptosConsumo =
        {
            ConceptoAsiento.DetalleVale, ConceptoAsiento.TotalVales
        };

        private static readonly ConceptoAsiento[] ConceptosPlanilla =
        {
            ConceptoAsiento.PlanillaIngreso, ConceptoAsiento.PlanillaDescuento, ConceptoAsiento.PlanillaAporteGasto,
            ConceptoAsiento.PlanillaAportePorPagar, ConceptoAsiento.PlanillaNeto
        };

        private static readonly ConceptoAsiento[] ConceptosBeneficios =
        {
            ConceptoAsiento.BeneficioGasto, ConceptoAsiento.BeneficioPorPagar
        };

        // Planilla y provisión de beneficios comparten orígenes de cuenta, anexo y tipo de trabajador.
        private static bool EsPlanilla(ProcesoAsiento p) =>
            p == ProcesoAsiento.PlanillaSemanal || p == ProcesoAsiento.ProvisionBeneficios;

        private static bool EsProvision(ProcesoAsiento p) =>
            p == ProcesoAsiento.ProvisionCompraNotaIngreso || p == ProcesoAsiento.ProvisionOrdenServicio
            || p == ProcesoAsiento.ProvisionCajaChica;

        private static bool EsVenta(ProcesoAsiento p) => p == ProcesoAsiento.ProvisionVenta;

        private static bool EsTransferencia(ProcesoAsiento p) =>
            p == ProcesoAsiento.TransferenciaNotaIngreso || p == ProcesoAsiento.TransferenciaOrdenServicio;

        private static bool EsCancelacionVenta(ProcesoAsiento p) => p == ProcesoAsiento.CancelacionVenta;

        private static bool EsCanjeCobranzaDudosa(ProcesoAsiento p) => p == ProcesoAsiento.CanjeCobranzaDudosa;

        private static ConceptoAsiento[] ConceptosPermitidos(ProcesoAsiento p) =>
            p == ProcesoAsiento.PlanillaSemanal ? ConceptosPlanilla
            : p == ProcesoAsiento.ProvisionBeneficios ? ConceptosBeneficios
            : p == ProcesoAsiento.CancelacionProveedor ? ConceptosPermitidosCancelacionProveedor
            : p == ProcesoAsiento.ReversionCajaChica ? ConceptosReversionCajaChica
            : EsVenta(p) ? ConceptosProvisionVenta
            : EsCancelacionVenta(p) ? ConceptosCancelacionVenta
            : EsCanjeCobranzaDudosa(p) ? ConceptosCanjeCobranzaDudosa
            : EsProvision(p) ? ConceptosProvision : EsTransferencia(p) ? ConceptosTransferencia : ConceptosConsumo;

        protected PlantillaAsientoValidator(IUnitOfWork uow)
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.");

            RuleFor(x => x.Process)
                .IsInEnum().WithMessage("El proceso no es válido.");

            RuleFor(x => x.TipoAsientoCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El tipo de asiento es obligatorio.")
                .MustAsync(async (c, ct) =>
                    await uow.Contabilidad.Catalogos.TiposAsiento.Query()
                        .AnyAsync(t => t.Code == c.Trim().ToUpper() && t.IsActive, ct))
                .WithMessage("El tipo de asiento no existe o está inactivo.");

            // Cuenta de compras: solo en la provisión de compras por nota de ingreso.
            RuleFor(x => x.PurchaseAccountCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("La cuenta de compras es obligatoria para la provisión de compras.")
                .MustAsync(async (c, ct) => await AccountExists(uow, c!, ct))
                .WithMessage("La cuenta de compras no existe o está inactiva.")
                .When(x => x.Process == ProcesoAsiento.ProvisionCompraNotaIngreso);

            RuleFor(x => x.PurchaseAccountCode)
                .Must(c => string.IsNullOrWhiteSpace(c))
                .WithMessage("La cuenta de compras solo aplica a la provisión de compras de la nota de ingreso.")
                .When(x => x.Process != ProcesoAsiento.ProvisionCompraNotaIngreso);

            // Consumo: comprobante y texto fijo obligatorios.
            RuleFor(x => x.ComprobantePagoCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El comprobante de pago es obligatorio para el consumo de vales.")
                .MustAsync(async (c, ct) =>
                    await uow.Comunes.ComprobantesPago.Query()
                        .AnyAsync(p => p.Code == c!.Trim().ToUpper() && p.IsActive, ct))
                .WithMessage("El comprobante de pago no existe o está inactivo.")
                .When(x => x.Process == ProcesoAsiento.ConsumoVales);

            RuleFor(x => x.ComprobantePagoCode)
                .Must(c => string.IsNullOrWhiteSpace(c))
                .WithMessage("El comprobante de pago de la plantilla solo aplica al consumo de vales.")
                .When(x => x.Process != ProcesoAsiento.ConsumoVales);

            RuleFor(x => x.DescriptionText)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El texto de la descripción es obligatorio para el consumo de vales.")
                .MaximumLength(500)
                .When(x => x.Process == ProcesoAsiento.ConsumoVales);

            RuleFor(x => x.DescriptionText)
                .MaximumLength(500)
                .When(x => x.Process != ProcesoAsiento.ConsumoVales);

            // Planilla: planta de las cuentas del concepto y del neto.
            RuleFor(x => x.PlantaCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("La planta es obligatoria para la planilla y la provisión de beneficios.")
                .MustAsync(async (c, ct) =>
                    await uow.Comunes.Plantas.Query().AnyAsync(p => p.Code == c!.Trim().ToUpper(), ct))
                .WithMessage("La planta no existe.")
                .When(x => EsPlanilla(x.Process));

            RuleFor(x => x.Lines)
                .NotEmpty().WithMessage("La plantilla debe tener al menos una línea.");

            RuleFor(x => x.Lines)
                .Custom((lines, context) => ValidateLines(context.InstanceToValidate, lines, context))
                .When(x => x.Lines is { Count: > 0 });

            RuleFor(x => x.Lines)
                .MustAsync(async (lines, ct) =>
                {
                    var codes = lines
                        .Where(l => l.AccountSource == OrigenCuentaAsiento.Fija && !string.IsNullOrWhiteSpace(l.AccountCode))
                        .Select(l => l.AccountCode!.Trim().ToUpper())
                        .Distinct()
                        .ToList();

                    if (codes.Count == 0)
                    {
                        return true;
                    }

                    var found = await uow.Contabilidad.Maestros.CuentasContables.Query()
                        .Where(c => codes.Contains(c.Code) && c.IsActive)
                        .CountAsync(ct);

                    return found == codes.Count;
                })
                .WithMessage("Alguna cuenta fija de las líneas no existe o está inactiva.")
                .When(x => x.Lines is { Count: > 0 });

            RuleFor(x => x.Lines)
                .MustAsync(async (lines, ct) =>
                {
                    var codes = lines
                        .Where(l => !string.IsNullOrWhiteSpace(l.CurrencyCode))
                        .Select(l => l.CurrencyCode!.Trim().ToUpper())
                        .Distinct()
                        .ToList();

                    if (codes.Count == 0)
                    {
                        return true;
                    }

                    var found = await uow.Comunes.Monedas.Query()
                        .Where(m => codes.Contains(m.Code) && m.IsActive)
                        .CountAsync(ct);

                    return found == codes.Count;
                })
                .WithMessage("Alguna moneda de las líneas no existe o está inactiva.")
                .When(x => x.Lines is { Count: > 0 });

            RuleFor(x => x.Lines)
                .MustAsync(async (lines, ct) =>
                {
                    var codes = lines
                        .Where(l => !string.IsNullOrWhiteSpace(l.ValeTypeCode))
                        .Select(l => l.ValeTypeCode!.Trim().ToUpper())
                        .Distinct()
                        .ToList();

                    if (codes.Count == 0)
                    {
                        return true;
                    }

                    var found = await uow.Logistica.Catalogos.TiposVale.Query()
                        .Where(t => codes.Contains(t.Code))
                        .CountAsync(ct);

                    return found == codes.Count;
                })
                .WithMessage("Algún tipo de vale de las líneas no existe.")
                .When(x => x.Lines is { Count: > 0 });
        }

        private static async Task<bool> AccountExists(IUnitOfWork uow, string code, CancellationToken ct)
            => await uow.Contabilidad.Maestros.CuentasContables.Query()
                .AnyAsync(c => c.Code == code.Trim().ToUpper() && c.IsActive, ct);

        private static void ValidateLines(
            IPlantillaAsientoCabecera plantilla,
            List<PlantillaAsientoLineaInput> lines,
            ValidationContext<T> context)
        {
            var process = plantilla.Process;
            var allowed = ConceptosPermitidos(process);

            if (lines.Select(l => l.Order).Distinct().Count() != lines.Count)
            {
                context.AddFailure("Lines", "El orden de las líneas no puede repetirse.");
            }

            foreach (var line in lines)
            {
                var label = $"Línea {line.Order}";

                if (line.Order <= 0)
                {
                    context.AddFailure("Lines", $"{label}: el orden debe ser mayor a 0.");
                }

                if (!System.Enum.IsDefined(line.Concept) || !System.Enum.IsDefined(line.Nature)
                    || !System.Enum.IsDefined(line.AccountSource) || !System.Enum.IsDefined(line.AnnexSource)
                    || !System.Enum.IsDefined(line.DescriptionSource) || !System.Enum.IsDefined(line.AccountingType))
                {
                    context.AddFailure("Lines", $"{label}: algún valor de enumeración no es válido.");
                    continue;
                }

                if (!allowed.Contains(line.Concept))
                {
                    context.AddFailure("Lines", $"{label}: el concepto {line.Concept} no aplica al proceso {process}.");
                }

                if (line.AccountSource == OrigenCuentaAsiento.Fija)
                {
                    if (string.IsNullOrWhiteSpace(line.AccountCode))
                    {
                        context.AddFailure("Lines", $"{label}: la cuenta es obligatoria cuando el origen de la cuenta es Fija.");
                    }
                }
                else if (!string.IsNullOrWhiteSpace(line.AccountCode))
                {
                    context.AddFailure("Lines", $"{label}: solo se indica cuenta cuando el origen de la cuenta es Fija.");
                }

                if (line.AccountSource == OrigenCuentaAsiento.LineaDocumento && line.Concept != ConceptoAsiento.DetalleDocumento)
                {
                    context.AddFailure("Lines", $"{label}: la cuenta de la línea del documento solo aplica al concepto DetalleDocumento.");
                }

                if (line.AccountSource == OrigenCuentaAsiento.CuentaPorPagarProveedor && line.Concept != ConceptoAsiento.TotalDocumento)
                {
                    context.AddFailure("Lines", $"{label}: la cuenta por pagar del proveedor solo aplica al concepto TotalDocumento.");
                }

                if (line.Concept == ConceptoAsiento.DetalleDocumento && line.AccountSource == OrigenCuentaAsiento.CuentaPorPagarProveedor)
                {
                    context.AddFailure("Lines", $"{label}: DetalleDocumento no puede usar la cuenta por pagar del proveedor.");
                }

                if (line.AccountSource == OrigenCuentaAsiento.SubCentroCosto && line.Concept != ConceptoAsiento.DetalleVale)
                {
                    context.AddFailure("Lines", $"{label}: la cuenta del subcentro de costo solo aplica al concepto DetalleVale.");
                }

                if (line.AnnexSource == OrigenAnexoAsiento.LineaDocumento && line.Concept != ConceptoAsiento.DetalleDocumento)
                {
                    context.AddFailure("Lines", $"{label}: el anexo de la línea del documento solo aplica al concepto DetalleDocumento.");
                }

                if (line.AccountSource == OrigenCuentaAsiento.CuentaPorPagarProveedor && EsVenta(process))
                {
                    context.AddFailure("Lines", $"{label}: la provisión de ventas no usa cuentas por pagar de proveedor (use una cuenta fija).");
                }

                if (line.AnnexSource == OrigenAnexoAsiento.Cliente && !EsVenta(process) && !EsCancelacionVenta(process)
                    && !EsCanjeCobranzaDudosa(process))
                {
                    context.AddFailure("Lines", $"{label}: el anexo del cliente solo aplica a la provisión de ventas, a la cancelación de ventas y al canje de cobranza dudosa.");
                }

                if (line.AccountSource == OrigenCuentaAsiento.CuentaPago
                    && (line.Concept != ConceptoAsiento.PagoRecibido || !EsCancelacionVenta(process)))
                {
                    context.AddFailure("Lines", $"{label}: la cuenta del pago solo aplica al concepto PagoRecibido de la cancelación de ventas.");
                }

                if (line.Concept == ConceptoAsiento.PagoRecibido && line.AccountSource != OrigenCuentaAsiento.CuentaPago)
                {
                    context.AddFailure("Lines", $"{label}: PagoRecibido usa la cuenta del pago (caja o banco).");
                }

                if ((EsCancelacionVenta(process) || EsCanjeCobranzaDudosa(process)) && line.Concept == ConceptoAsiento.DetalleDocumento
                    && line.AccountSource != OrigenCuentaAsiento.LineaDocumento)
                {
                    context.AddFailure("Lines", $"{label}: el detalle de la cancelación o del canje usa la cuenta de la línea del documento.");
                }

                if ((EsCancelacionVenta(process) || EsCanjeCobranzaDudosa(process))
                    && line.Concept is ConceptoAsiento.CobranzaDudosa or ConceptoAsiento.DiferenciaCambioGanancia
                        or ConceptoAsiento.DiferenciaCambioPerdida
                    && line.AccountSource != OrigenCuentaAsiento.Fija)
                {
                    context.AddFailure("Lines", $"{label}: {line.Concept} usa una cuenta fija.");
                }

                if (!string.IsNullOrWhiteSpace(line.CurrencyCode) && !EsVenta(process))
                {
                    context.AddFailure("Lines", $"{label}: la moneda de la línea solo aplica a la provisión de ventas.");
                }

                if (line.AnnexSource == OrigenAnexoAsiento.Proveedor && !EsProvision(process)
                    && process != ProcesoAsiento.CancelacionProveedor)
                {
                    context.AddFailure("Lines", $"{label}: el anexo del proveedor solo aplica a la provisión de compras o de orden de servicio.");
                }

                if (line.AnnexSource == OrigenAnexoAsiento.ArticuloSubCentro && line.Concept != ConceptoAsiento.DetalleVale)
                {
                    context.AddFailure("Lines", $"{label}: el anexo por artículo y subcentro solo aplica al concepto DetalleVale.");
                }

                if (!string.IsNullOrWhiteSpace(line.ValeTypeCode) && line.Concept != ConceptoAsiento.DetalleVale)
                {
                    context.AddFailure("Lines", $"{label}: el tipo de vale solo aplica al concepto DetalleVale.");
                }

                if (line.DescriptionSource == OrigenDescripcionAsiento.TextoPlantilla
                    && string.IsNullOrWhiteSpace(plantilla.DescriptionText) && !EsPlanilla(process))
                {
                    context.AddFailure("Lines", $"{label}: usa el texto de la plantilla pero la plantilla no define el texto de la descripción.");
                }
            }

            foreach (var line in lines)
            {
                var label = $"Línea {line.Order}";
                var esOrigenPlanilla = line.AccountSource is OrigenCuentaAsiento.ConceptoTrabajador
                    or OrigenCuentaAsiento.DistribucionTrabajador;

                if (!EsPlanilla(process) && (esOrigenPlanilla || line.AnnexSource == OrigenAnexoAsiento.ConceptoTrabajador
                    || !string.IsNullOrWhiteSpace(line.WorkerTypeCode)))
                {
                    context.AddFailure("Lines", $"{label}: usa un dato que solo aplica a la planilla semanal.");
                }

                if (EsPlanilla(process) && !esOrigenPlanilla && line.AccountSource != OrigenCuentaAsiento.Fija)
                {
                    context.AddFailure("Lines", $"{label}: en la planilla la cuenta es Fija, del concepto o de la distribución.");
                }

                if (EsPlanilla(process) && line.AnnexSource is not (OrigenAnexoAsiento.Ninguno or OrigenAnexoAsiento.ConceptoTrabajador))
                {
                    context.AddFailure("Lines", $"{label}: en la planilla el anexo es Ninguno o el del concepto.");
                }
            }

            if (EsPlanilla(process))
            {
                foreach (var concepto in ConceptosPermitidos(process))
                {
                    var tipos = lines.Where(l => l.Concept == concepto)
                        .Select(l => (l.WorkerTypeCode ?? string.Empty).Trim().ToUpperInvariant())
                        .ToList();

                    if (tipos.Count == 0)
                    {
                        context.AddFailure("Lines", $"Falta la línea del concepto {concepto}.");
                    }
                    else if (tipos.Distinct().Count() != tipos.Count)
                    {
                        context.AddFailure("Lines", $"El concepto {concepto} no puede repetirse para el mismo tipo de trabajador.");
                    }
                }
            }

            if (!lines.Any(l => l.Nature == NaturalezaAsiento.Debe) || !lines.Any(l => l.Nature == NaturalezaAsiento.Haber))
            {
                context.AddFailure("Lines", "La plantilla debe tener al menos una línea al Debe y una al Haber.");
            }

            if (EsVenta(process))
            {
                if (lines.Count(l => l.Concept == ConceptoAsiento.TotalDocumento) == 0)
                {
                    context.AddFailure("Lines", "La provisión de ventas necesita al menos una línea de concepto TotalDocumento (cuenta del cliente).");
                }

                if (lines.Count(l => l.Concept == ConceptoAsiento.DetalleDocumento) == 0)
                {
                    context.AddFailure("Lines", "La provisión de ventas necesita al menos una línea de concepto DetalleDocumento (cuenta del producto).");
                }

                // Cada moneda con línea propia no puede repetir el concepto TotalDocumento ni Igv.
                foreach (var concepto in new[] { ConceptoAsiento.TotalDocumento, ConceptoAsiento.Igv })
                {
                    var porMoneda = lines
                        .Where(l => l.Concept == concepto)
                        .Select(l => (l.CurrencyCode ?? string.Empty).Trim().ToUpperInvariant())
                        .ToList();

                    if (porMoneda.Distinct().Count() != porMoneda.Count)
                    {
                        context.AddFailure("Lines", $"El concepto {concepto} no puede repetirse para la misma moneda.");
                    }
                }
            }

            if (EsCancelacionVenta(process))
            {
                var detalleDoc = lines.Where(l => l.Concept == ConceptoAsiento.DetalleDocumento).ToList();

                if (detalleDoc.Count != 1 || detalleDoc[0].Nature != NaturalezaAsiento.Haber)
                {
                    context.AddFailure("Lines", "La cancelación de ventas necesita exactamente una línea DetalleDocumento al Haber (la nota de crédito se invierte sola).");
                }

                if (lines.Count(l => l.Concept == ConceptoAsiento.PagoRecibido) != 1
                    || lines.First(l => l.Concept == ConceptoAsiento.PagoRecibido).Nature != NaturalezaAsiento.Debe)
                {
                    context.AddFailure("Lines", "La cancelación de ventas necesita exactamente una línea PagoRecibido al Debe.");
                }

                var dudosa = lines.Where(l => l.Concept == ConceptoAsiento.CobranzaDudosa).ToList();
                if (dudosa.Count is not (0 or 2)
                    || (dudosa.Count == 2 && dudosa.Select(l => l.Nature).Distinct().Count() != 2))
                {
                    context.AddFailure("Lines", "La cobranza dudosa necesita dos líneas: una al Debe y otra al Haber (o ninguna).");
                }

                foreach (var (concepto, naturaleza) in new[]
                         {
                             (ConceptoAsiento.DiferenciaCambioGanancia, NaturalezaAsiento.Haber),
                             (ConceptoAsiento.DiferenciaCambioPerdida, NaturalezaAsiento.Debe)
                         })
                {
                    var l = lines.Where(x => x.Concept == concepto).ToList();
                    if (l.Count != 1 || l[0].Nature != naturaleza)
                    {
                        context.AddFailure("Lines", $"La cancelación de ventas necesita exactamente una línea {concepto} al {naturaleza}.");
                    }
                }
            }

            if (EsCanjeCobranzaDudosa(process))
            {
                var detalleDoc = lines.Where(l => l.Concept == ConceptoAsiento.DetalleDocumento).ToList();

                if (detalleDoc.Count != 1 || detalleDoc[0].Nature != NaturalezaAsiento.Haber
                    || detalleDoc[0].AnnexSource != OrigenAnexoAsiento.LineaDocumento)
                {
                    context.AddFailure("Lines", "El canje de cobranza dudosa necesita exactamente una línea DetalleDocumento al Haber con el anexo de la línea del documento (la cuenta 12 de su provisión).");
                }

                var dudosa = lines.Where(l => l.Concept == ConceptoAsiento.CobranzaDudosa).ToList();
                if (!dudosa.Any(l => l.Nature == NaturalezaAsiento.Debe) || !dudosa.Any(l => l.Nature == NaturalezaAsiento.Haber))
                {
                    context.AddFailure("Lines", "El canje de cobranza dudosa necesita líneas CobranzaDudosa al Debe y al Haber (legacy: 12910101 y 94110107 al Debe, 19210101 al Haber).");
                }

                foreach (var (concepto, naturaleza) in new[]
                         {
                             (ConceptoAsiento.DiferenciaCambioGanancia, NaturalezaAsiento.Haber),
                             (ConceptoAsiento.DiferenciaCambioPerdida, NaturalezaAsiento.Debe)
                         })
                {
                    var l = lines.Where(x => x.Concept == concepto).ToList();
                    if (l.Count != 1 || l[0].Nature != naturaleza)
                    {
                        context.AddFailure("Lines", $"El canje de cobranza dudosa necesita exactamente una línea {concepto} al {naturaleza}.");
                    }
                }
            }

            if (process == ProcesoAsiento.CancelacionProveedor)
            {
                foreach (var concepto in ConceptosCancelacionProveedor)
                {
                    if (lines.Count(l => l.Concept == concepto) != 1)
                    {
                        context.AddFailure("Lines", $"La cancelación a proveedores necesita exactamente una línea de concepto {concepto}.");
                    }
                }

                foreach (var (concepto, naturaleza) in new[]
                         {
                             (ConceptoAsiento.DiferenciaCambioGanancia, NaturalezaAsiento.Haber),
                             (ConceptoAsiento.DiferenciaCambioPerdida, NaturalezaAsiento.Debe)
                         })
                {
                    var dif = lines.Where(x => x.Concept == concepto).ToList();
                    if (dif.Count > 1 || (dif.Count == 1 && dif[0].Nature != naturaleza))
                    {
                        context.AddFailure("Lines", $"La cancelación a proveedores admite una sola línea {concepto}, al {naturaleza}.");
                    }
                }

                foreach (var line in lines)
                {
                    var label = $"Línea {line.Order}";

                    var cuentaEsperada = line.Concept switch
                    {
                        ConceptoAsiento.PagoDocumento => OrigenCuentaAsiento.CuentaProvisionDocumento,
                        ConceptoAsiento.PagoRetencion => OrigenCuentaAsiento.Fija,
                        ConceptoAsiento.DiferenciaCambioGanancia => OrigenCuentaAsiento.Fija,
                        ConceptoAsiento.DiferenciaCambioPerdida => OrigenCuentaAsiento.Fija,
                        ConceptoAsiento.PagoTotal => OrigenCuentaAsiento.CuentaBancariaPago,
                        _ => line.AccountSource
                    };

                    if (line.AccountSource != cuentaEsperada)
                    {
                        context.AddFailure("Lines", $"{label}: el concepto {line.Concept} usa el origen de cuenta {cuentaEsperada}.");
                    }

                    if (line.AnnexSource == OrigenAnexoAsiento.AnexoProvisionDocumento && line.Concept != ConceptoAsiento.PagoDocumento)
                    {
                        context.AddFailure("Lines", $"{label}: el anexo de la provisión solo aplica al concepto PagoDocumento.");
                    }

                    if (line.Concept == ConceptoAsiento.PagoDocumento && line.AnnexSource != OrigenAnexoAsiento.AnexoProvisionDocumento)
                    {
                        context.AddFailure("Lines", $"{label}: PagoDocumento toma el anexo de la línea de provisión del documento.");
                    }

                    if (line.InvertsOnCreditNote && line.Concept != ConceptoAsiento.PagoDocumento)
                    {
                        context.AddFailure("Lines", $"{label}: solo PagoDocumento cambia de naturaleza en nota de crédito.");
                    }
                }
            }

            if (process == ProcesoAsiento.ConsumoVales)
            {
                var detalle = lines.Where(l => l.Concept == ConceptoAsiento.DetalleVale).ToList();

                if (detalle.Count == 0)
                {
                    context.AddFailure("Lines", "El consumo de vales necesita al menos una línea de concepto DetalleVale.");
                }

                if (detalle.Count(l => string.IsNullOrWhiteSpace(l.ValeTypeCode)) != 1)
                {
                    context.AddFailure("Lines", "Debe haber exactamente una línea DetalleVale general (sin tipo de vale).");
                }

                var tipos = detalle
                    .Where(l => !string.IsNullOrWhiteSpace(l.ValeTypeCode))
                    .Select(l => l.ValeTypeCode!.Trim().ToUpperInvariant())
                    .ToList();

                if (tipos.Distinct().Count() != tipos.Count)
                {
                    context.AddFailure("Lines", "No puede haber dos líneas DetalleVale para el mismo tipo de vale.");
                }

                if (lines.Count(l => l.Concept == ConceptoAsiento.TotalVales) != 1)
                {
                    context.AddFailure("Lines", "El consumo de vales necesita exactamente una línea de concepto TotalVales.");
                }

                if (detalle.Any(l => l.AccountSource != OrigenCuentaAsiento.SubCentroCosto && l.AccountSource != OrigenCuentaAsiento.Fija))
                {
                    context.AddFailure("Lines", "Las líneas DetalleVale usan la cuenta del subcentro de costo o una cuenta fija.");
                }

                if (lines.Any(l => l.Concept == ConceptoAsiento.TotalVales && l.AccountSource != OrigenCuentaAsiento.Fija))
                {
                    context.AddFailure("Lines", "La línea TotalVales usa una cuenta fija.");
                }
            }
        }
    }
}
