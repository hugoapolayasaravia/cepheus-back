using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Config.GetPlaniConfig;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Config.UpdatePlaniConfig;

/// <summary>Cambia el valor de un parámetro editable. El valor se valida según el tipo de dato del parámetro.</summary>
public sealed record UpdatePlaniConfigCommand(string Code, string Valor) : IRequest<PlaniConfigResponse>;
