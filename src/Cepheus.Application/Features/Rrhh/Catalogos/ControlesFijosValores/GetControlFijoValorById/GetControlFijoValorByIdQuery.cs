using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.GetControlFijoValorById
{
    public record GetControlFijoValorByIdQuery(int Id) : IRequest<ControlFijoValorResponse>;
}
