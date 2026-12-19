using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.UpdateConceptoTipoTrabajador
{
    public record UpdateConceptoTipoTrabajadorCommand(
        int Id,
        string TipoTrabajadorCode,
        string ConceptoCode,
        string? AccountCode,
        string? AnnexCode,
        bool IsFixedIncome,
        int SortOrder,
        int SecondarySortOrder,
        byte[] RowVersion
    ) : IRequest<ConceptoTipoTrabajadorResponse>;
}
