using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.UpdateConcepto
{
    public record UpdateConceptoCommand(
        string Code,
        string Name,
        string? ShortName,
        bool AffectsCts,
        bool AffectsVacation,
        bool AffectsGratification,
        bool IsProfitShare,
        byte[] RowVersion
    ) : IRequest<ConceptoResponse>;
}
