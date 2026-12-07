using Cepheus.Domain.Logistica.Enum;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.Pedidos.CrearArticulos
{
    /// <summary>
    /// Una línea del pedido que no tiene artículo (descripción libre). Los datos del artículo solo se exigen si el nombre
    /// no existe ya en el maestro: si existe, la línea se enlaza a ese artículo y el resto se ignora.
    /// </summary>
    public record CrearArticuloLineaInput(
        int ItemNumber,
        string Name,
        string? UnidadMedidaCode,
        string? SubFamiliaCode,
        AbcClass? AbcClass,
        string? TipoArticuloCode,
        string? PlanCode,
        decimal MinStock,
        decimal MaxStock,
        decimal LeadTimeDays);

    public record CrearArticulosPedidoBody(List<CrearArticuloLineaInput> Lineas);

    /// <summary>
    /// Legacy w_pedidos.ue_set_btn_grb_crear_articulos: crea en el maestro los artículos de las líneas de descripción libre
    /// del pedido y deja las líneas enlazadas (código, descripción y unidad). Sin artículo no se puede cotizar ni comprar.
    /// Todo o nada, en una sola transacción.
    /// </summary>
    public record CrearArticulosPedidoCommand(
        string PlantaCode,
        string PedidoCode,
        List<CrearArticuloLineaInput> Lineas
    ) : IRequest<CrearArticulosPedidoResponse>;

    public record CrearArticuloLineaResultado(int ItemNumber, string ArticuloCode, string ArticuloName, string UnidadMedidaCode, bool Creado);

    public record CrearArticulosPedidoResponse(int Creados, int Vinculados, List<CrearArticuloLineaResultado> Lineas);
}
