using Cepheus.Application.Features.Logistica.Catalogos.UsuariosPlanta.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Catalogos.UsuariosPlanta.SetUsuarioPlantaPrincipal
{
    /// <summary>Marca la planta indicada como la principal del usuario (las demás dejan de serlo).</summary>
    public record SetUsuarioPlantaPrincipalCommand(int UserId, string PlantaCode) : IRequest<UsuarioPlantaResponse>;
}
