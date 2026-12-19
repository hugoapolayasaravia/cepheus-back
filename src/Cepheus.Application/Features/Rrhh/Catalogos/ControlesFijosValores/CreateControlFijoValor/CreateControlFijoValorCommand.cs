using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.CreateControlFijoValor
{
    public record CreateControlFijoValorCommand(string ControlFijoCode,
        decimal Value,
        DateTime ValidFrom,
        DateTime? ValidTo
    ) : IRequest<ControlFijoValorResponse>;
}
