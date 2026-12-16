namespace Cepheus.Application.Features.Contabilidad.Reportes.CancelacionesProveedores.GetReporteCancelacionesProveedores;

public sealed record ReporteCancelacionesProveedoresResponse(
    DateTime? FechaDesde,
    DateTime? FechaHasta,
    int TotalOperaciones,
    int TotalFilas,
    decimal TotalPagoSol,
    IReadOnlyList<ReporteCancelacionFilaResponse> Filas);

/// <summary>Una fila por documento cancelado; los datos de la operación se repiten en cada fila.</summary>
/// <param name="Tipo">Proveedores, Clientes o Mixtos.</param>
/// <param name="Origen">C = documento de compra, V = documento de venta (Clientes y Mixtos).</param>
public sealed record ReporteCancelacionFilaResponse(
    string OperacionCode,
    string Tipo,
    string ProveedorRuc,
    string ProveedorNombre,
    DateTime FechaEmision,
    string NumeroCheque,
    string BancoCode,
    string BancoNombre,
    string? NumeroComprobanteRetencion,
    string Estado,
    bool Impreso,
    string Origen,
    string ComprobantePagoCode,
    string NumeroDocumento,
    DateTime FechaEmisionDocumento,
    string? AsientoProvisionCode,
    decimal TotalDocumentoSol,
    decimal PagoSol);
