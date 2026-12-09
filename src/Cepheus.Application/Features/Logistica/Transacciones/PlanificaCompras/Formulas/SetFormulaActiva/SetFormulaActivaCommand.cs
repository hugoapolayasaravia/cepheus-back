using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Formulas.SetFormulaActiva;

/// <summary>Activa una opción de fórmula de un concepto (desactiva las demás del mismo concepto).</summary>
public sealed record SetFormulaActivaCommand(string ConceptoCode, string OpcionCode) : IRequest<PlaniMensajeResponse>;
