using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.CreateControlFijo
{
    public record CreateControlFijoCommand(
        string Code,
        string Name,
        string CalculationType
    ) : IRequest<ControlFijoResponse>;
}
