using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Feriados.CreateFeriado
{
    public record CreateFeriadoCommand(
        DateTime Date,
        string? Name
    ) : IRequest<FeriadoResponse>;
}
