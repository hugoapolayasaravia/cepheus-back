using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.EnviarCorreoOrdenServicio
{
    /// <summary>Correo propuesto para el proveedor: destinatarios (contactos con correo), asunto y texto fijo editable.</summary>
    public record GetCorreoOrdenServicioQuery(string PlantaCode, string Code) : IRequest<CorreoOrdenServicioPropuesta>;

    /// <param name="To">Destinatario propuesto (el contacto principal del proveedor), varios separados por «;».</param>
    /// <param name="Disponibles">Todos los correos de contactos activos del proveedor.</param>
    public record CorreoOrdenServicioPropuesta(string To, string Subject, string Body, IReadOnlyList<string> Disponibles);
}
