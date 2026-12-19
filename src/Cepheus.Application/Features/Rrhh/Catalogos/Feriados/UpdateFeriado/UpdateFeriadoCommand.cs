using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Feriados.UpdateFeriado
{
    public record UpdateFeriadoCommand(
        int Id,
        DateTime Date,
        string? Name,
        byte[] RowVersion
    ) : IRequest<FeriadoResponse>;
}
