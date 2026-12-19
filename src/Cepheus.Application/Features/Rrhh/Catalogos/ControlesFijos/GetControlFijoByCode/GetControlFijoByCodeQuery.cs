using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.GetControlFijoByCode
{
    public record GetControlFijoByCodeQuery(string Code) : IRequest<ControlFijoResponse>;
}
