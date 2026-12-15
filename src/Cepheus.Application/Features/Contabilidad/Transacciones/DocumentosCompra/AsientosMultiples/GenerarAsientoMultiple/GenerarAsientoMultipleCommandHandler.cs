using System.Data;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Maestros.PeriodosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Comunes.TiposCambio.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosNotaIngreso.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.GenerarAsientoMultiple
{
    /// <summary>
    /// Asiento múltiple de compras (legacy: w_com_reg_asientos_multiples.ue_generarasiento): UN asiento con los
    /// documentos marcados. Glosa «ASIENTO MULTIPLE - COMPRAS», fecha de proceso = hoy, período abierto, y cada
    /// documento debe haberse recibido en el año-mes elegido o antes. Los destinos se generan una sola vez al final
    /// y cada documento queda con el código del asiento como asiento de provisión.
    /// </summary>
    public class GenerarAsientoMultipleCommandHandler : IRequestHandler<GenerarAsientoMultipleCommand, AsientoMultipleResponse>
    {
        public const string Glosa = "ASIENTO MULTIPLE - COMPRAS";

        private readonly IUnitOfWork _uow;

        public GenerarAsientoMultipleCommandHandler(IUnitOfWork uow) => _uow = uow;

        public Task<AsientoMultipleResponse> Handle(GenerarAsientoMultipleCommand r, CancellationToken ct)
        {
            var anio = r.Anio.Trim();
            var mes = r.Mes.Trim().PadLeft(2, '0');
            return _uow.ExecuteInTransactionAsync(token => CoreAsync(r, anio, mes, token), IsolationLevel.ReadCommitted, ct);
        }

        private async Task<AsientoMultipleResponse> CoreAsync(GenerarAsientoMultipleCommand r, string anio, string mes, CancellationToken ct)
        {
            var claves = r.Documentos
                .Select(d => new DocumentoCompraClave(d.ComprobantePagoCode.Trim().ToUpperInvariant(), d.ProveedorCode.Trim().ToUpperInvariant(), d.NumeroDocumento.Trim()))
                .Distinct()
                .ToList();

            await PeriodoContableRules.EnsureOpenAsync(_uow, anio, mes, ct);

            var plantilla = await _uow.Contabilidad.Maestros.PlantillasAsiento.Query()
                .AsNoTracking()
                .Include(p => p.Lines)
                .Where(p => p.IsActive && (p.Process == ProcesoAsiento.ProvisionOrdenServicio || p.Process == ProcesoAsiento.ProvisionCompraNotaIngreso))
                .OrderBy(p => p.Process == ProcesoAsiento.ProvisionOrdenServicio ? 0 : 1)
                .FirstOrDefaultAsync(ct)
                ?? throw new InvalidOperationException("No existe una plantilla de asiento activa de provisión de compras.");

            var hoy = DateTime.Today;
            var tc = await TipoCambioRules.GetVentaAsync(_uow, TipoCambioRules.MonedaReferencia, hoy, ct);
            if (!tc.HasValue || tc.Value <= 0)
            {
                throw new InvalidOperationException($"Tipo de cambio no registrado para el {hoy:dd/MM/yyyy}.");
            }

            await _uow.AcquireAppLockAsync(AsientoNumeroGenerator.LockResource(anio, mes, plantilla.TipoAsientoCode), 15000, ct);
            var correlativo = await AsientoNumeroGenerator.NextAsync(_uow, anio, mes, plantilla.TipoAsientoCode, ct);

            var asiento = new AsientoContable
            {
                Anio = anio,
                Mes = mes,
                TipoAsientoCode = plantilla.TipoAsientoCode,
                Numero = correlativo,
                Descripcion = Glosa,
                FechaProceso = hoy,
                TipoCambio = tc.Value,
                Estado = EstadoAsiento.Pendiente,
                Origen = OrigenAsiento.Logistica
            };

            var docs = new List<DocumentoCompra>();
            foreach (var k in claves)
            {
                var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                    .Include(d => d.Proveedor)
                    .Include(d => d.Detalles)
                    .FirstOrDefaultAsync(d => d.ComprobantePagoCode == k.ComprobantePagoCode && d.ProveedorCode == k.ProveedorCode
                                              && d.NumeroDocumento == k.NumeroDocumento, ct)
                    ?? throw new KeyNotFoundException($"Documento {k.ComprobantePagoCode} {k.NumeroDocumento} del proveedor {k.ProveedorCode} no encontrado.");

                var etiqueta = $"{doc.ComprobantePagoCode} {doc.NumeroDocumento} {doc.ProveedorCode}";
                if (!string.IsNullOrWhiteSpace(doc.AsientoProvisionCode))
                {
                    throw new InvalidOperationException($"Documento ya tiene Asiento de provisión ... {etiqueta}");
                }

                if (doc.Detalles.Count == 0)
                {
                    throw new InvalidOperationException($"El documento no tiene líneas ... {etiqueta}");
                }

                var recepcion = doc.FechaRecepcion.Date;
                if (string.CompareOrdinal(recepcion.Year.ToString("0000") + recepcion.Month.ToString("00"), anio + mes) > 0)
                {
                    throw new InvalidOperationException(
                        $"{recepcion:yyyyMM}, mayor que el año y mes de provisión ... {anio}{mes} ... {etiqueta}");
                }

                var cuentaPorPagar = await ProveedorCuentaPorPagarResolver.ResolverAsync(_uow, doc.ProveedorCode, doc.MonedaCode, ct);
                var fuente = AsientoDocumentoCompraGenerator.BuildFuente(doc, cuentaPorPagar);
                await AsientoPlantillaMotor.BuildAsync(_uow, plantilla, fuente, asiento, ct);
                docs.Add(doc);
            }

            await AsientoDestinoGenerator.ApplyAsync(_uow, asiento, ct);
            AsientoCuadre.EnsureBalanced(asiento);

            await _uow.Contabilidad.Transacciones.AsientosContables.AddAsync(asiento, ct);
            foreach (var d in docs) d.AsientoProvisionCode = asiento.Codigo;
            await _uow.SaveChangesAsync(ct);

            return new AsientoMultipleResponse
            {
                AsientoCodigo = asiento.Codigo,
                Documentos = docs.Count,
                Message = $"Se generó el asiento {asiento.Codigo} con {docs.Count} documento(s)."
            };
        }
    }
}
