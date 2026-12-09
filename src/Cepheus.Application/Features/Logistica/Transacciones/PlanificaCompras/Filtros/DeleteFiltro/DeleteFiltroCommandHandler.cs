using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.DeleteFiltro;

public sealed class DeleteFiltroCommandHandler : IRequestHandler<DeleteFiltroCommand, PlaniMensajeResponse>
{
    private readonly IUnitOfWork _uow;

    public DeleteFiltroCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<PlaniMensajeResponse> Handle(DeleteFiltroCommand request, CancellationToken ct)
    {
        var filtro = await _uow.Logistica.Transacciones.PlaniFiltros.Query()
            .FirstOrDefaultAsync(f => f.Id == request.Id, ct)
            ?? throw new KeyNotFoundException("El filtro no existe.");

        _uow.Logistica.Transacciones.PlaniFiltros.Remove(filtro);
        await _uow.SaveChangesAsync(ct);

        return new PlaniMensajeResponse($"Filtro eliminado: {filtro.Nombre}");
    }
}
