namespace Cepheus.Application.Features.Contabilidad.Reportes.EstadoCuentaProveedores.GetReporteEstadoCuentaProveedores;

public sealed record ReporteEstadoCuentaProveedoresResponse(
    DateTime FechaCorte,
    int TotalDocumentos,
    decimal TotalSol,
    decimal PendienteSol,
    decimal Periodo1Sol,
    decimal Periodo2Sol,
    decimal Periodo3Sol,
    decimal Periodo4Sol,
    decimal Periodo5Sol,
    IReadOnlyList<ReporteEstadoCuentaFilaResponse> Filas);

/// <summary>Documento pendiente a la fecha de corte. PagadoSol ya descuenta los pagos hechos después del corte.</summary>
public sealed record ReporteEstadoCuentaFilaResponse(
    string PlantaCode,
    string ProveedorCode,
    string ProveedorRuc,
    string ProveedorNombre,
    string ComprobantePagoCode,
    string NumeroDocumento,
    DateTime FechaEmision,
    DateTime FechaRecepcion,
    DateTime FechaVencimiento,
    decimal TotalSol,
    decimal PagadoSol,
    decimal PendienteSol,
    int Dias,
    decimal Periodo1Sol,
    decimal Periodo2Sol,
    decimal Periodo3Sol,
    decimal Periodo4Sol,
    decimal Periodo5Sol);
