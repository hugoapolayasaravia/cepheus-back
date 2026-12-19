using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.CreateConcepto
{
    public record CreateConceptoCommand(
        string Code,
        string Name,
        string? ShortName,
        bool AffectsCts,
        bool AffectsVacation,
        bool AffectsGratification,
        bool IsProfitShare
    ) : IRequest<ConceptoResponse>;
}
