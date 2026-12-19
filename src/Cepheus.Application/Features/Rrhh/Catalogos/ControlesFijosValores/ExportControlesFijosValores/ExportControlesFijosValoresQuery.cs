using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.ExportControlesFijosValores
{
    /// <summary>Exportación a Excel/PDF: mismos filtros y orden que el listado, sin paginar.</summary>
    public class ExportControlesFijosValoresQuery : ExportListQueryBase, IRequest<ExportFileResponse>
    {
    }
}
