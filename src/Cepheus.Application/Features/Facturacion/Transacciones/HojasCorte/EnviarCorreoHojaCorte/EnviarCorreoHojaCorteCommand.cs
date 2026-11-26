using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.EnviarCorreoHojaCorte;

/// <param name="To">Uno o varios correos separados por «;» o «,».</param>
public sealed record EnviarCorreoHojaCorteRequest(string To, string Subject, string? Body);

public sealed record EnviarCorreoHojaCorteCommand(string Year, string Code, EnviarCorreoHojaCorteRequest Request) : IRequest<EnviarCorreoHojaCorteResult>;

public sealed record EnviarCorreoHojaCorteResult(bool Enviado);
