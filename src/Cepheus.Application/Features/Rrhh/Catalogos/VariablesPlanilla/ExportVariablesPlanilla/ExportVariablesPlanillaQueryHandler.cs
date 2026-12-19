using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;
using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.ExportVariablesPlanilla
{
    public class ExportVariablesPlanillaQueryHandler : IRequestHandler<ExportVariablesPlanillaQuery, ExportFileResponse>
    {
        private static readonly IReadOnlyList<ExportColumn<VariablePlanillaResponse>> Catalogo = new List<ExportColumn<VariablePlanillaResponse>>
        {
            new("code", "Código", f => f.Code),
            new("name", "Nombre", f => f.Name),
            new("kind", "Clase", f => f.Kind == "F" ? "Fija o del sistema" : f.Kind == "C" ? "Calculada" : f.Kind == "A" ? "Acumulada de conceptos" : f.Kind),
            new("value", "Valor (solo fijas)", f => f.Value),
            new("conceptType", "Tipo de concepto (solo acumuladas)", f => f.ConceptType == "A" ? "Ingreso" : f.ConceptType == "C" ? "Descuento" : f.ConceptType == "P" ? "Aporte del empleador" : f.ConceptType),
            new("definition", "Definición (expresión o códigos de conceptos)", f => f.Definition),
            new("availableInPayroll", "Disponible en fórmulas de planilla", f => f.AvailableInPayroll ? "Sí" : "No"),
            new("availableInCts", "Disponible en fórmulas de CTS", f => f.AvailableInCts ? "Sí" : "No"),
            new("availableInGratification", "Disponible en fórmulas de gratificación", f => f.AvailableInGratification ? "Sí" : "No"),
            new("isActive", "Estado", f => ExportBuilder.Estado(f.IsActive)),
            new("createdAt", "Creado", f => HoraLocal.Convertir(f.CreatedAt)),
            new("updatedAt", "Modificado", f => HoraLocal.Convertir(f.UpdatedAt)),
            new("createdBy", "Creado por", f => f.CreatedBy),
            new("updatedBy", "Modificado por", f => f.UpdatedBy),
        };

        private static readonly string[] PorDefecto = { "code", "name", "kind", "value", "conceptType", "definition", "availableInPayroll", "availableInCts", "availableInGratification", "isActive" };

        private readonly IUnitOfWork _uow;
        private readonly IExportService _exportService;
        private readonly IReportSettings _reportSettings;
        private readonly ICurrentUserService _currentUser;

        public ExportVariablesPlanillaQueryHandler(
            IUnitOfWork uow, IExportService exportService,
            IReportSettings reportSettings, ICurrentUserService currentUser)
        {
            _uow = uow;
            _exportService = exportService;
            _reportSettings = reportSettings;
            _currentUser = currentUser;
        }

        public async Task<ExportFileResponse> Handle(ExportVariablesPlanillaQuery request, CancellationToken cancellationToken)
        {
            var formato = request.Format ?? ExportFormat.Excel;
            var query = _uow.Rrhh.Catalogos.VariablesPlanilla.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.Code.ToLower().Contains(search) ||
                    t.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.Code)
                : query.ApplySort(request.SortBy, (request.SortDesc ?? false));

            var proyeccion = sortedQuery.Select(VariablePlanillaProjection.Select);

            var filas = await proyeccion
                .Take(ExportBuilder.MaxFilas(formato) + 1)
                .ToListAsync(cancellationToken);

            return ExportBuilder.Build(
                _exportService, _reportSettings, _currentUser, formato,
                "Variables de planilla", "variablesplanilla", filas, Catalogo, request.Columns, PorDefecto,
                ExportBuilder.Filtros(request.Search, request.IsActive));
        }
    }
}
