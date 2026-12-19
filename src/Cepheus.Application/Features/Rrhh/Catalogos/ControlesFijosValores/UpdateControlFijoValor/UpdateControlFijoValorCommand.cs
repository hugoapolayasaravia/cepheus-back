using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.UpdateControlFijoValor
{
    public record UpdateControlFijoValorCommand(
        int Id,
        string ControlFijoCode,
        decimal Value,
        DateTime ValidFrom,
        DateTime? ValidTo,
        byte[] RowVersion
    ) : IRequest<ControlFijoValorResponse>;
}
