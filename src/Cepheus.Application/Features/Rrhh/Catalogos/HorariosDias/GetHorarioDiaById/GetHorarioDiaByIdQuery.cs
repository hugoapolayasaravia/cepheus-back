using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.GetHorarioDiaById
{
    public record GetHorarioDiaByIdQuery(int Id) : IRequest<HorarioDiaResponse>;
}
