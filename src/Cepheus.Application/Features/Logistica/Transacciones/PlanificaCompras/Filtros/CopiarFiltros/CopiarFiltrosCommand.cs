using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.CopiarFiltros;

/// <summary>Copia todos los filtros de una planta a otra (el nombre queda con el sufijo " (Copia)").</summary>
public sealed record CopiarFiltrosCommand(string PlantaOrigenCode, string PlantaDestinoCode)
    : IRequest<CopiarFiltrosResponse>;

public sealed record CopiarFiltrosResponse(int FiltrosCopiados, string Mensaje);
