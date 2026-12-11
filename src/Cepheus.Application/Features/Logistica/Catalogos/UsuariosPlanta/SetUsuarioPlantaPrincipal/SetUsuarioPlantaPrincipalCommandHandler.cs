using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Catalogos.UsuariosPlanta.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Catalogos.UsuariosPlanta.SetUsuarioPlantaPrincipal
{
    public class SetUsuarioPlantaPrincipalCommandHandler
        : IRequestHandler<SetUsuarioPlantaPrincipalCommand, UsuarioPlantaResponse>
    {
        private readonly IUnitOfWork _uow;

        public SetUsuarioPlantaPrincipalCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<UsuarioPlantaResponse> Handle(
            SetUsuarioPlantaPrincipalCommand request, CancellationToken cancellationToken)
        {
            var plantaCode = request.PlantaCode.Trim().ToUpperInvariant();

            var asignaciones = await _uow.Logistica.Catalogos.UsuariosPlanta.Query()
                .Where(a => a.UserId == request.UserId)
                .ToListAsync(cancellationToken);

            var destino = asignaciones.FirstOrDefault(a => a.PlantaCode == plantaCode)
                ?? throw new KeyNotFoundException(
                    $"Asignación usuario/planta {request.UserId}/{plantaCode} no encontrada.");

            foreach (var a in asignaciones) a.IsPrincipal = a.PlantaCode == plantaCode;
            await _uow.SaveChangesAsync(cancellationToken);

            return await _uow.Logistica.Catalogos.UsuariosPlanta.Query()
                .AsNoTracking()
                .Where(a => a.UserId == request.UserId && a.PlantaCode == plantaCode)
                .Select(a => new UsuarioPlantaResponse
                {
                    UserId = a.UserId,
                    UserEmail = a.User.Email,
                    UserFullName = a.User.FirstName + " " + a.User.LastName,
                    PlantaCode = a.PlantaCode,
                    PlantaName = a.Planta.Name,
                    IsPrincipal = a.IsPrincipal,
                    CreatedAt = a.CreatedAt,
                    UpdatedAt = a.UpdatedAt,
                    CreatedBy = a.CreatedBy,
                    UpdatedBy = a.UpdatedBy,
                    RowVersion = a.RowVersion
                })
                .FirstAsync(cancellationToken);
        }
    }
}
