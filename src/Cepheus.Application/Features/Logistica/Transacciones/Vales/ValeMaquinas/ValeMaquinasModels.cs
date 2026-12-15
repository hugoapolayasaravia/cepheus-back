using Cepheus.Domain.Logistica.Enum;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.Vales.ValeMaquinas;

/// <summary>Línea de máquina/herramienta prestada en un vale (legacy MValesDetMaq).</summary>
public sealed class ValeMaquinaResponse
{
    public string PlantaCode { get; set; } = default!;
    public string ValeCode { get; set; } = default!;
    public string MaquinaCode { get; set; } = default!;
    public string MaquinaName { get; set; } = default!;
    public DateTime FechaProceso { get; set; }
    public decimal Cantidad { get; set; }
    public string Hora { get; set; } = default!;
    public EstadoValeMaquina Estado { get; set; }
    public string EstadoName { get; set; } = default!;
}

/// <summary>Stock del almacén, pendiente (retirado sin devolver) y disponible de una máquina.</summary>
public sealed class MaquinaStockResponse
{
    public string PlantaCode { get; set; } = default!;
    public string MaquinaCode { get; set; } = default!;
    public string MaquinaName { get; set; } = default!;
    public decimal Stock { get; set; }
    public decimal Reservado { get; set; }
    public decimal Disponible { get; set; }
}

/// <summary>Vale que tiene retirada (pendiente) una máquina (legacy Consulta_Reserva_Maquinas).</summary>
public sealed class MaquinaReservaResponse
{
    public string ValeCode { get; set; } = default!;
    public DateTime FechaProceso { get; set; }
    public string Hora { get; set; } = default!;
    public decimal Cantidad { get; set; }
    public string TrabajadorCode { get; set; } = default!;
    public string TrabajadorName { get; set; } = default!;
}

public sealed record ListValeMaquinasQuery(string PlantaCode, string ValeCode)
    : IRequest<List<ValeMaquinaResponse>>;

public sealed record GetMaquinaStockQuery(string PlantaCode, string MaquinaCode, string? ValeCode)
    : IRequest<MaquinaStockResponse>;

public sealed record GetMaquinaReservasQuery(string PlantaCode, string MaquinaCode)
    : IRequest<List<MaquinaReservaResponse>>;

public sealed record CreateValeMaquinaCommand(
    string PlantaCode, string ValeCode, string MaquinaCode,
    DateTime FechaProceso, decimal Cantidad, string Hora)
    : IRequest<List<ValeMaquinaResponse>>;

public sealed record UpdateValeMaquinaCommand(
    string PlantaCode, string ValeCode, string MaquinaCode,
    DateTime FechaProceso, decimal Cantidad, string Hora)
    : IRequest<List<ValeMaquinaResponse>>;

public sealed record DeleteValeMaquinaCommand(string PlantaCode, string ValeCode, string MaquinaCode)
    : IRequest<List<ValeMaquinaResponse>>;

/// <summary>Devuelve la herramienta al almacén (legacy ue_devuelve): estado 25 -> 14.</summary>
public sealed record DevolverValeMaquinaCommand(string PlantaCode, string ValeCode, string MaquinaCode)
    : IRequest<List<ValeMaquinaResponse>>;

public sealed record ValeMaquinaRequest(DateTime FechaProceso, decimal Cantidad, string Hora);
public sealed record CreateValeMaquinaRequest(string MaquinaCode, DateTime FechaProceso, decimal Cantidad, string Hora);
