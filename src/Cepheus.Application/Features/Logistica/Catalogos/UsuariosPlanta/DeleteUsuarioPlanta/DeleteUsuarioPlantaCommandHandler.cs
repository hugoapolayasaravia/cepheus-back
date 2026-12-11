using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Catalogos.UsuariosPlanta.DeleteUsuarioPlanta
{
    public class DeleteUsuarioPlantaCommandHandler : IRequestHandler<DeleteUsuarioPlantaCommand>
    {
        private readonly IUnitOfWork _uow;

        public DeleteUsuarioPlantaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(DeleteUsuarioPlantaCommand request, CancellationToken cancellationToken)
        {
            var plantaCode = request.PlantaCode.Trim().ToUpperInvariant();

            var entity = await _uow.Logistica.Catalogos.UsuariosPlanta.Query()
                .FirstOrDefaultAsync(a => a.UserId == request.UserId && a.PlantaCode == plantaCode, cancellationToken);

            if (entity is null)
            {
                throw new KeyNotFoundException(
                    $"Asignación usuario/planta {request.UserId}/{plantaCode} no encontrada.");
            }

            _uow.Logistica.Catalogos.UsuariosPlanta.Remove(entity);

            // Si se elimina la principal, otra planta del usuario pasa a ser la principal.
            if (entity.IsPrincipal)
            {
                var siguiente = await _uow.Logistica.Catalogos.UsuariosPlanta.Query()
                    .Where(a => a.UserId == request.UserId && a.PlantaCode != plantaCode)
                    .OrderBy(a => a.PlantaCode)
                    .FirstOrDefaultAsync(cancellationToken);
                if (siguiente is not null) siguiente.IsPrincipal = true;
            }
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
