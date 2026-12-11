using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.EnviarCorreoOrdenCompra
{
    /// <param name="To">Uno o varios correos separados por «;» o «,».</param>
    public record EnviarCorreoOrdenCompraRequest(string To, string Subject, string? Body);

    public record EnviarCorreoOrdenCompraCommand(string PlantaCode, string Code, EnviarCorreoOrdenCompraRequest Request) : IRequest<OrdenCompraResponse>;
}
