using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.CajasChica.Common;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.CajasChica.GenerarDocumentosCajaChica
{
    public class GenerarDocumentosCajaChicaCommandHandler : IRequestHandler<GenerarDocumentosCajaChicaCommand, CajaChicaResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _currentUser;
        private readonly IPasswordHasher _hasher;

        public GenerarDocumentosCajaChicaCommandHandler(IUnitOfWork uow, ICurrentUserService currentUser, IPasswordHasher hasher)
        {
            _uow = uow;
            _currentUser = currentUser;
            _hasher = hasher;
        }

        public async Task<CajaChicaResponse> Handle(GenerarDocumentosCajaChicaCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            await CajaChicaAprobacionSupervisor.ValidarAsync(_uow, _currentUser, _hasher, request.ClaveSupervisor, cancellationToken);

            try
            {
                await _uow.ExecuteInTransactionAsync(async ct =>
                {
                    var caja = await _uow.Contabilidad.Transacciones.CajasChica.Query()
                        .Include(c => c.Details)
                        .FirstOrDefaultAsync(c => c.Code == code, ct)
                        ?? throw new KeyNotFoundException($"Caja chica {code} no encontrada.");

                    var asiento = (caja.ProvisionAsientoCode ?? string.Empty).Trim();
                    if (asiento.Length != 13 || caja.Status != EstadoCajaChica.Procesado)
                    {
                        throw new InvalidOperationException(
                            "Nª de Asiento de Provisión está vacío: la caja debe estar Procesada con su asiento de provisión.");
                    }

                    var conDocumento = caja.Details
                        .Where(d => d.ComprobantePagoCode != CajaChicaRules.ComprobanteSinDocumento)
                        .OrderBy(d => d.ItemNumber)
                        .ToList();

                    if (conDocumento.Count == 0)
                    {
                        throw new InvalidOperationException("No existen datos en el detalle de Caja Chica, verificar...");
                    }

                    foreach (var d in conDocumento)
                    {
                        if ((d.ProveedorCode ?? string.Empty).Trim().Length != 5)
                        {
                            throw new InvalidOperationException(
                                $"Código de proveedor no registrado en documento : {d.ComprobantePagoCode} {d.NumeroDocumento}, verifique...");
                        }
                    }

                    var formaPago = await _uow.Logistica.Catalogos.FormasPago.Query().AsNoTracking()
                        .FirstOrDefaultAsync(f => f.Code == CajaChicaDocumentoBuilder.FormaPago, ct)
                        ?? throw new InvalidOperationException($"No existe la forma de pago {CajaChicaDocumentoBuilder.FormaPago}.");

                    var hoy = DateTime.UtcNow.Date;
                    var creados = 0;

                    foreach (var d in conDocumento)
                    {
                        var documento = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                            .Include(x => x.Detalles)
                            .FirstOrDefaultAsync(x => x.ComprobantePagoCode == d.ComprobantePagoCode
                                                      && x.NumeroDocumento == d.NumeroDocumento
                                                      && x.ProveedorCode == d.ProveedorCode, ct);

                        if (documento is not null)
                        {
                            var asientoDoc = (documento.AsientoProvisionCode ?? string.Empty).Trim();
                            if (asientoDoc.Length > 0 && (asientoDoc != asiento || documento.Origen != OrigenDocumentoCompra.CajaChica))
                            {
                                throw new InvalidOperationException(
                                    $"Documento de Compras {d.ComprobantePagoCode} {d.NumeroDocumento} {d.ProveedorCode} ya tiene generado el asiento de provisión {asientoDoc}.");
                            }

                            if (asientoDoc.Length == 0)
                            {
                                foreach (var det in documento.Detalles.ToList())
                                {
                                    _uow.Contabilidad.Transacciones.DocumentoCompraDetalles.Remove(det);
                                }

                                _uow.Contabilidad.Transacciones.DocumentosCompra.Remove(documento);
                                await _uow.SaveChangesAsync(ct);
                                documento = null;
                            }
                        }

                        if (documento is null)
                        {
                            documento = await CajaChicaDocumentoBuilder.BuildAsync(_uow, caja, d, formaPago.Days, asiento, conDocumento, ct);
                            await _uow.Contabilidad.Transacciones.DocumentosCompra.AddAsync(documento, ct);
                            creados++;
                        }

                        // Cancelación del documento (legacy: pagados = totals, estado 03).
                        documento.PagadoSol = documento.TotalSol;
                        documento.Estado = EstadoDocumentoCompra.Cancelado;
                        documento.FechaCancelacion = hoy;
                    }

                    await _uow.SaveChangesAsync(ct);
                    return creados;
                }, System.Data.IsolationLevel.ReadCommitted, cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "La caja chica fue modificada por otro proceso. Recargue los datos e intente nuevamente.");
            }

            _uow.ClearTracking();
            return (await CajaChicaMapper.LoadAsync(_uow, code, cancellationToken))!;
        }
    }
}
