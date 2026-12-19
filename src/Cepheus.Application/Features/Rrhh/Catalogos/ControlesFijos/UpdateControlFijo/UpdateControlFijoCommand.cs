using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.UpdateControlFijo
{
    public record UpdateControlFijoCommand(
        string Code,
        string Name,
        string CalculationType,
        byte[] RowVersion
    ) : IRequest<ControlFijoResponse>;
}
