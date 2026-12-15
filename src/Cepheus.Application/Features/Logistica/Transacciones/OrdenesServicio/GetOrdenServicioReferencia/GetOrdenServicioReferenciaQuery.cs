using Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.GetOrdenServicioReferencia;

public sealed record GetOrdenServicioReferenciaQuery(string PlantaCode, string ComprobantePagoReferenciaCode, string ProveedorCode, string NumeroDocumento)
    : IRequest<OrdenServicioResponse>;
