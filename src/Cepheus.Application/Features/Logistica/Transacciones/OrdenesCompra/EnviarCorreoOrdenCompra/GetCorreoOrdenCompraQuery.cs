using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.EnviarCorreoOrdenCompra
{
    /// <summary>Correo propuesto para el proveedor: destinatarios (contactos con correo), asunto y texto fijo editable.</summary>
    public record GetCorreoOrdenCompraQuery(string PlantaCode, string Code) : IRequest<CorreoOrdenCompraPropuesta>;

    /// <param name="To">Destinatario propuesto (el contacto principal del proveedor), varios separados por «;».</param>
    /// <param name="Disponibles">Todos los correos de contactos activos del proveedor.</param>
    public record CorreoOrdenCompraPropuesta(string To, string Subject, string Body, IReadOnlyList<string> Disponibles);
}
