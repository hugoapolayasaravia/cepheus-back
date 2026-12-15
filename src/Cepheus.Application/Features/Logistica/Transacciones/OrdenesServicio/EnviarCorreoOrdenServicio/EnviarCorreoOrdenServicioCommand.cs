using Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.EnviarCorreoOrdenServicio
{
    /// <param name="To">Uno o varios correos separados por «;» o «,».</param>
    public record EnviarCorreoOrdenServicioRequest(string To, string Subject, string? Body);

    public record EnviarCorreoOrdenServicioCommand(string PlantaCode, string Code, EnviarCorreoOrdenServicioRequest Request) : IRequest<OrdenServicioResponse>;
}
