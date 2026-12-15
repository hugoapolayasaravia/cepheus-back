using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.GetGuiasPendientesTransporte
{
    public class GetGuiasPendientesTransporteQueryHandler
        : IRequestHandler<GetGuiasPendientesTransporteQuery, List<GuiaTransporteResponse>>
    {
        /// <summary>Legacy: ue_set_btn_transportistas busca 60 días antes de la emisión del documento.</summary>
        public const int DiasAtras = 60;

        private readonly IUnitOfWork _uow;

        public GetGuiasPendientesTransporteQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<GuiaTransporteResponse>> Handle(
            GetGuiasPendientesTransporteQuery request, CancellationToken cancellationToken)
        {
            var tdo = request.ComprobantePagoCode.Trim().ToUpperInvariant();
            var prv = request.ProveedorCode.Trim().ToUpperInvariant();
            var numero = request.NumeroDocumento.Trim();

            var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .AsNoTracking()
                .Include(d => d.Proveedor)
                .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tdo && d.ProveedorCode == prv && d.NumeroDocumento == numero,
                    cancellationToken)
                ?? throw new KeyNotFoundException($"Documento {tdo} {numero} del proveedor {prv} no encontrado.");

            var ruc = doc.Proveedor.DocumentNumber.Trim();
            var hasta = (request.Hasta ?? doc.FechaEmision).Date;
            var desde = (request.Desde ?? hasta.AddDays(-DiasAtras)).Date;
            var hastaFin = hasta.AddDays(1);

            var asignadas = _uow.Contabilidad.Transacciones.DocumentoCompraGuiasTransporte.Query();

            return await _uow.Facturacion.Transacciones.GuiasRemisionVenta.Query()
                .AsNoTracking()
                .Where(g => g.Transportista.DocumentNumber == ruc
                            && g.IssueDate >= desde && g.IssueDate < hastaFin
                            && !asignadas.Any(t => t.GuiaNumber == g.Number))
                .OrderBy(g => g.IssueDate).ThenBy(g => g.Number)
                .Select(g => new GuiaTransporteResponse
                {
                    GuiaNumber = g.Number,
                    PlantaCode = g.PlantCode,
                    FechaEmision = g.IssueDate,
                    ClienteCode = g.ClienteCode,
                    ClienteName = g.Cliente.Name,
                    TransportistaCode = g.TransportistaCode,
                    Motivo = g.Motive.ToString(),
                    Estado = g.Status.ToString()
                })
                .ToListAsync(cancellationToken);
        }
    }
}
