using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Feriados.GetFeriadoById
{
    public record GetFeriadoByIdQuery(int Id) : IRequest<FeriadoResponse>;
}
