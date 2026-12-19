using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.ExportConceptosTiposTrabajador
{
    public class ExportConceptosTiposTrabajadorQueryHandler : IRequestHandler<ExportConceptosTiposTrabajadorQuery, ExportFileResponse>
    {
        private static readonly IReadOnlyList<ExportColumn<ConceptoTipoTrabajadorResponse>> Catalogo = new List<ExportColumn<ConceptoTipoTrabajadorResponse>>
        {
            new("tipoTrabajadorName", "Tipo de trabajador", f => f.TipoTrabajadorName),
            new("conceptoName", "Concepto", f => f.ConceptoName),
            new("accountCode", "Cuenta contable", f => f.AccountCode),
            new("annexCode", "Anexo contable", f => f.AnnexCode),
            new("isFixedIncome", "Remuneración fija (renta de 5ta)", f => f.IsFixedIncome ? "Sí" : "No"),
            new("sortOrder", "Orden", f => f.SortOrder),
            new("secondarySortOrder", "Orden secundario", f => f.SecondarySortOrder),
            new("isActive", "Estado", f => ExportBuilder.Estado(f.IsActive)),
            new("createdAt", "Creado", f => HoraLocal.Convertir(f.CreatedAt)),
            new("updatedAt", "Modificado", f => HoraLocal.Convertir(f.UpdatedAt)),
            new("createdBy", "Creado por", f => f.CreatedBy),
            new("updatedBy", "Modificado por", f => f.UpdatedBy),
        };

        private static readonly string[] PorDefecto = { "tipoTrabajadorName", "conceptoName", "accountCode", "annexCode", "isFixedIncome", "sortOrder", "secondarySortOrder", "isActive" };

        private readonly IUnitOfWork _uow;
        private readonly IExportService _exportService;
        private readonly IReportSettings _reportSettings;
        private readonly ICurrentUserService _currentUser;

        public ExportConceptosTiposTrabajadorQueryHandler(
            IUnitOfWork uow, IExportService exportService,
            IReportSettings reportSettings, ICurrentUserService currentUser)
        {
            _uow = uow;
            _exportService = exportService;
            _reportSettings = reportSettings;
            _currentUser = currentUser;
        }

        public async Task<ExportFileResponse> Handle(ExportConceptosTiposTrabajadorQuery request, CancellationToken cancellationToken)
        {
            var formato = request.Format ?? ExportFormat.Excel;
            var query = _uow.Rrhh.Catalogos.ConceptosTiposTrabajador.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.TipoTrabajadorCode.ToLower().Contains(search) ||
                    t.TipoTrabajador.Name.ToLower().Contains(search) ||
                    t.ConceptoCode.ToLower().Contains(search) ||
                    t.Concepto.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.TipoTrabajadorCode).ThenBy(t => t.SortOrder)
                : query.ApplySort(request.SortBy, (request.SortDesc ?? false));

            var proyeccion = sortedQuery.Select(ConceptoTipoTrabajadorProjection.Select);

            var filas = await proyeccion
                .Take(ExportBuilder.MaxFilas(formato) + 1)
                .ToListAsync(cancellationToken);

            return ExportBuilder.Build(
                _exportService, _reportSettings, _currentUser, formato,
                "Conceptos por tipo de trabajador", "conceptostipostrabajador", filas, Catalogo, request.Columns, PorDefecto,
                ExportBuilder.Filtros(request.Search, request.IsActive));
        }
    }
}
