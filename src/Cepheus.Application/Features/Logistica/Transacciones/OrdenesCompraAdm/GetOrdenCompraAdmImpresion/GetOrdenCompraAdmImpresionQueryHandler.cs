using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.GetOrdenCompraAdmImpresion
{
    public class GetOrdenCompraAdmImpresionQueryHandler
        : IRequestHandler<GetOrdenCompraAdmImpresionQuery, OrdenCompraAdmImpresionResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetOrdenCompraAdmImpresionQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<OrdenCompraAdmImpresionResponse> Handle(
            GetOrdenCompraAdmImpresionQuery request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim().ToUpperInvariant();

            var o = await _uow.Logistica.Transacciones.OrdenesCompraAdministracion.Query()
                .AsNoTracking()
                .Include(x => x.Detalles)
                .Include(x => x.Proveedor)
                .Include(x => x.Comprador)
                .Include(x => x.Moneda)
                .Include(x => x.LugarEnvio)
                .Include(x => x.FormaPago)
                .Include(x => x.NotaCompra)
                .Include(x => x.ComprobantePago)
                .FirstOrDefaultAsync(x => x.Code == code, cancellationToken)
                ?? throw new KeyNotFoundException($"Orden de Compra de Administración {code} no encontrada.");

            // Contacto principal activo (o el primero activo) del proveedor.
            var contacto = await _uow.Logistica.Maestros.ProveedorContactos.Query()
                .AsNoTracking()
                .Where(c => c.ProveedorCode == o.ProveedorCode && c.IsActive)
                .OrderByDescending(c => c.IsPrimary)
                .ThenBy(c => c.FirstName)
                .FirstOrDefaultAsync(cancellationToken);

            string? aprobadorNombre = null;
            if (!string.IsNullOrWhiteSpace(o.AprobadoPor) && o.AprobadoPor != OrdenCompraAdmRules.AprobadoAutomaticamente)
            {
                var login = o.AprobadoPor.Trim().ToLower();
                var u = await _uow.Administracion.Users.Query()
                    .AsNoTracking()
                    .Where(x => x.Login.ToLower() == login)
                    .Select(x => new { x.FirstName, x.LastName })
                    .FirstOrDefaultAsync(cancellationToken);
                aprobadorNombre = u is null ? o.AprobadoPor : $"{u.FirstName} {u.LastName}".Trim();
            }

            return new OrdenCompraAdmImpresionResponse
            {
                Code = o.Code,
                Estado = o.Estado.ToString(),
                CreatedAt = o.CreatedAt,
                FechaEntrega = o.FechaEntrega,
                ComprobantePagoCode = o.ComprobantePagoCode,
                ComprobantePagoName = o.ComprobantePago.Name,
                AfectaIgv = o.ComprobantePago.AffectsIgv,
                AfectaRenta = o.ComprobantePago.AffectsIncomeTax,
                AfectaFonavi = o.ComprobantePago.AffectsFonavi,
                EsNoGravable = o.ComprobantePago.IsNonTaxable,
                EsServicio = o.ComprobantePago.IsService,
                AfectaIgvExterior = o.ComprobantePago.AffectsForeignIgv,
                EmitirDocumento = o.EmitirDocumento,
                ProveedorCode = o.ProveedorCode,
                ProveedorName = o.Proveedor.LegalName,
                ProveedorDocumento = o.Proveedor.DocumentNumber,
                ProveedorContacto = contacto is null ? null : $"{contacto.FirstName} {contacto.LastName}".Trim(),
                ProveedorTelefono = contacto is null ? null : (contacto.Phone ?? contacto.MobilePhone),
                CompradorName = o.Comprador.Name,
                MonedaCode = o.MonedaCode,
                MonedaSimbolo = o.Moneda.Symbol,
                LugarEnvioName = o.LugarEnvio.Name,
                LugarEnvioDireccion = o.LugarEnvio.Address,
                FormaPagoName = o.FormaPago.Name,
                NotaCompraName = o.NotaCompra?.Name,
                Observaciones1 = o.Observaciones1,
                Observaciones2 = o.Observaciones2,
                AprobadoPor = o.AprobadoPor,
                AprobadoPorNombre = aprobadorNombre,
                FechaAprobacion = o.FechaAprobacion,
                NetoCompra = o.NetoCompra,
                IgvCompra = o.IgvCompra,
                NoGravableCompra = o.NoGravableCompra,
                RentaCompra = o.RentaCompra,
                FonaviCompra = o.FonaviCompra,
                ServicioCompra = o.ServicioCompra,
                IgvExteriorCompra = o.IgvExteriorCompra,
                TotalCompra = o.TotalCompra,
                Detalles = o.Detalles.OrderBy(d => d.ItemNumber).Select(d => new OrdenCompraAdmImpresionLinea
                {
                    ItemNumber = d.ItemNumber,
                    Glosa = d.Glosa,
                    UnidadMedidaCode = d.UnidadMedidaCode,
                    Cantidad = d.Cantidad,
                    Precio = d.Precio,
                    Descuento = d.Descuento,
                    Total = d.Total,
                    SubCentroCostoCode = d.SubCentroCostoCode
                }).ToList()
            };
        }
    }
}
