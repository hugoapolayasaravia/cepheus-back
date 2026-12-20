using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.ExportSubAreasHorasAl40
{
    /// <summary>Exportación a Excel/PDF: mismos filtros y orden que el listado, sin paginar.</summary>
    public class ExportSubAreasHorasAl40Query : ExportListQueryBase, IRequest<ExportFileResponse>
    {
    }
}
