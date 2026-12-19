using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.CreateConceptoTipoTrabajador
{
    public record CreateConceptoTipoTrabajadorCommand(
        string TipoTrabajadorCode,
        string ConceptoCode,
        string? AccountCode,
        string? AnnexCode,
        bool IsFixedIncome,
        int SortOrder,
        int SecondarySortOrder
    ) : IRequest<ConceptoTipoTrabajadorResponse>;
}
