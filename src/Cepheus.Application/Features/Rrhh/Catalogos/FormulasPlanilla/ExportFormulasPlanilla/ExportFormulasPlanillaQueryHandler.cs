using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;
using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.ExportFormulasPlanilla
{
    public class ExportFormulasPlanillaQueryHandler : IRequestHandler<ExportFormulasPlanillaQuery, ExportFileResponse>
    {
        private static readonly IReadOnlyList<ExportColumn<FormulaPlanillaResponse>> Catalogo = new List<ExportColumn<FormulaPlanillaResponse>>
        {
            new("code", "Código", f => f.Code),
            new("formulaType", "Tipo de fórmula", f => f.FormulaType == "001" ? "Beneficios sociales (provisión)" : f.FormulaType == "002" ? "Pago de depósito CTS" : f.FormulaType == "003" ? "Pago de gratificación" : f.FormulaType == "004" ? "Pago de planilla" : f.FormulaType == "005" ? "Días trabajados" : f.FormulaType),
            new("tipoTrabajadorName", "Tipo de trabajador", f => f.TipoTrabajadorName),
            new("name", "Nombre", f => f.Name),
            new("expression", "Fórmula", f => f.Expression),
            new("periodsValue", "Periodos", f => f.PeriodsValue),
            new("accountCode", "Cuenta contable", f => f.AccountCode),
            new("annexCode", "Anexo contable", f => f.AnnexCode),
            new("isActive", "Estado", f => ExportBuilder.Estado(f.IsActive)),
            new("createdAt", "Creado", f => HoraLocal.Convertir(f.CreatedAt)),
            new("updatedAt", "Modificado", f => HoraLocal.Convertir(f.UpdatedAt)),
            new("createdBy", "Creado por", f => f.CreatedBy),
            new("updatedBy", "Modificado por", f => f.UpdatedBy),
        };

        private static readonly string[] PorDefecto = { "code", "formulaType", "tipoTrabajadorName", "name", "expression", "periodsValue", "accountCode", "annexCode", "isActive" };

        private readonly IUnitOfWork _uow;
        private readonly IExportService _exportService;
        private readonly IReportSettings _reportSettings;
        private readonly ICurrentUserService _currentUser;

        public ExportFormulasPlanillaQueryHandler(
            IUnitOfWork uow, IExportService exportService,
            IReportSettings reportSettings, ICurrentUserService currentUser)
        {
            _uow = uow;
            _exportService = exportService;
            _reportSettings = reportSettings;
            _currentUser = currentUser;
        }

        public async Task<ExportFileResponse> Handle(ExportFormulasPlanillaQuery request, CancellationToken cancellationToken)
        {
            var formato = request.Format ?? ExportFormat.Excel;
            var query = _uow.Rrhh.Catalogos.FormulasPlanilla.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.Code.ToLower().Contains(search) ||
                    t.Name.ToLower().Contains(search) ||
                    t.TipoTrabajador.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.FormulaType).ThenBy(t => t.TipoTrabajadorCode).ThenBy(t => t.Code)
                : query.ApplySort(request.SortBy, (request.SortDesc ?? false));

            var proyeccion = sortedQuery.Select(FormulaPlanillaProjection.Select);

            var filas = await proyeccion
                .Take(ExportBuilder.MaxFilas(formato) + 1)
                .ToListAsync(cancellationToken);

            return ExportBuilder.Build(
                _exportService, _reportSettings, _currentUser, formato,
                "Fórmulas de planilla", "formulasplanilla", filas, Catalogo, request.Columns, PorDefecto,
                ExportBuilder.Filtros(request.Search, request.IsActive));
        }
    }
}
