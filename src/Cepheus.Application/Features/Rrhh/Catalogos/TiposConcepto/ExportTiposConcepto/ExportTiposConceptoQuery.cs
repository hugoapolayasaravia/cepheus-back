using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.ExportTiposConcepto
{
    /// <summary>Exportación a Excel/PDF: mismos filtros y orden que el listado, sin paginar.</summary>
    public class ExportTiposConceptoQuery : ExportListQueryBase, IRequest<ExportFileResponse>
    {
    }
}
