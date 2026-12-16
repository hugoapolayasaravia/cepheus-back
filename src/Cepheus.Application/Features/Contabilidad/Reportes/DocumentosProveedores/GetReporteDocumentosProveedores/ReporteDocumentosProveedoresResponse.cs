namespace Cepheus.Application.Features.Contabilidad.Reportes.DocumentosProveedores.GetReporteDocumentosProveedores;

public sealed record ReporteDocumentosProveedoresResponse(
    DateTime FechaDesde,
    DateTime FechaHasta,
    int TotalDocumentos,
    decimal NetoSol,
    decimal IgvSol,
    decimal TotalSol,
    IReadOnlyList<ReporteDocumentoProveedorFilaResponse> Filas);

public sealed record ReporteDocumentoProveedorFilaResponse(
    string PlantaCode,
    string ComprobantePagoCode,
    string NumeroDocumento,
    string ProveedorCode,
    string ProveedorRuc,
    string ProveedorNombre,
    DateTime FechaEmision,
    DateTime FechaRecepcion,
    string MonedaCode,
    string Origen,
    decimal NetoSol,
    decimal IgvSol,
    decimal TotalSol,
    string? AsientoProvisionCode);
