using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.SetPagoProveedorDocumentos;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using FluentValidation;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.SetChequeMixtoDocumentos
{
    /// <summary>
    /// Documentos que cancela el cheque: de compra (como en Pagos a Proveedores) y de venta del cliente.
    /// Reemplaza ambos detalles. PagoSol / PagoRealSol son opcionales: si no se envían se usa el pendiente.
    /// En los documentos de venta se acepta el monto con cualquier signo (se normaliza al signo del documento) y puede
    /// superar al pendiente: el exceso queda como diferencia (legacy dw_2 itemchanged).
    /// </summary>
    public record SetChequeMixtoDocumentosCommand(
        string Code,
        List<PagoProveedorDocumentoInput> Compras,
        List<ChequeMixtoVentaInput> Ventas
    ) : IRequest<ChequeMixtoResponse>;

    public record ChequeMixtoVentaInput(
        string ComprobantePagoCode,
        string NumeroDocumento,
        string? PlantaCode,
        decimal? PagoRealSol
    );

    public class SetChequeMixtoDocumentosCommandValidator : AbstractValidator<SetChequeMixtoDocumentosCommand>
    {
        public SetChequeMixtoDocumentosCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().WithMessage("El código de operación es obligatorio.");
            RuleFor(x => x.Compras).NotNull().WithMessage("La lista de documentos de compra es obligatoria.");
            RuleFor(x => x.Ventas).NotNull().WithMessage("La lista de documentos de venta es obligatoria.");

            RuleForEach(x => x.Compras).ChildRules(d =>
            {
                d.RuleFor(x => x.ComprobantePagoCode).NotEmpty().WithMessage("El tipo de documento es obligatorio.")
                    .MaximumLength(2).WithMessage("El tipo de documento no puede exceder los 2 caracteres.");
                d.RuleFor(x => x.NumeroDocumento).NotEmpty().WithMessage("El número de documento es obligatorio.")
                    .MaximumLength(15).WithMessage("El número de documento no puede exceder los 15 caracteres.");
            });

            RuleForEach(x => x.Ventas).ChildRules(d =>
            {
                d.RuleFor(x => x.ComprobantePagoCode).NotEmpty().WithMessage("El tipo de documento de venta es obligatorio.")
                    .Must(t => ChequeMixtoRules.TiposDocumentoVenta.Contains((t ?? string.Empty).Trim()))
                    .WithMessage("El tipo de documento de venta debe ser 01, 03, 07 o 08.");
                d.RuleFor(x => x.NumeroDocumento).NotEmpty().WithMessage("El número de documento es obligatorio.")
                    .MaximumLength(15).WithMessage("El número de documento no puede exceder los 15 caracteres.");
            });

            RuleFor(x => x.Compras)
                .Must(l => l == null || l.Select(d => ((d.ComprobantePagoCode ?? string.Empty).Trim().ToUpper(), (d.NumeroDocumento ?? string.Empty).Trim())).Distinct().Count() == l.Count)
                .WithMessage("Hay documentos de compra repetidos en la lista.");

            RuleFor(x => x.Ventas)
                .Must(l => l == null || l.Select(d => ((d.ComprobantePagoCode ?? string.Empty).Trim(), (d.NumeroDocumento ?? string.Empty).Trim())).Distinct().Count() == l.Count)
                .WithMessage("Hay documentos de venta repetidos en la lista.");
        }
    }
}
