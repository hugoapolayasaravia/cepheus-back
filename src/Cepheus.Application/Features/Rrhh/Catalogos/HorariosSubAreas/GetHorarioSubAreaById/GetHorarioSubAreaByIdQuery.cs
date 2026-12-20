using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.GetHorarioSubAreaById
{
    public record GetHorarioSubAreaByIdQuery(int Id) : IRequest<HorarioSubAreaResponse>;
}
