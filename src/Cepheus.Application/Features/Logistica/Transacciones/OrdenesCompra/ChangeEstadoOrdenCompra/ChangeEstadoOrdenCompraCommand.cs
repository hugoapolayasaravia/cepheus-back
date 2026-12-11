// Cepheus.Application/Features/Logistica/Transacciones/OrdenesCompra/ChangeEstadoOrdenCompra/ChangeEstadoOrdenCompraCommand.cs
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.ChangeEstadoOrdenCompra
{
    public record ChangeEstadoOrdenCompraCommand(
        string PlantaCode,
        string Code,
        string NuevoEstado,
        // «Aprobación por usuario» (legacy): quien aprueba o devuelve a Pendiente se identifica con login y clave.
        string? AprobadorLogin = null,
        string? AprobadorClave = null,
        // Obligatorio al anular: breve explicación de por qué se anula.
        string? Motivo = null) : IRequest<OrdenCompraResponse>;
}