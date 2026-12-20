using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.ExportSubAreasRefrigerios
{
    public class ExportSubAreasRefrigeriosQueryHandler : IRequestHandler<ExportSubAreasRefrigeriosQuery, ExportFileResponse>
    {
        private static readonly IReadOnlyList<ExportColumn<SubAreaRefrigerioResponse>> Catalogo = new List<ExportColumn<SubAreaRefrigerioResponse>>
        {
            new("subAreaName", "Subárea", f => f.SubAreaName),
            new("tipoTrabajadorName", "Tipo de trabajador", f => f.TipoTrabajadorName),
            new("hasLunch", "Descuenta refrigerio (almuerzo)", f => f.HasLunch ? "Sí" : "No"),
            new("lunchMinutes", "Minutos de refrigerio", f => f.LunchMinutes),
            new("hasDinner", "Descuenta cena", f => f.HasDinner ? "Sí" : "No"),
            new("dinnerMinutes", "Minutos de cena", f => f.DinnerMinutes),
            new("isActive", "Estado", f => ExportBuilder.Estado(f.IsActive)),
            new("createdAt", "Creado", f => HoraLocal.Convertir(f.CreatedAt)),
            new("updatedAt", "Modificado", f => HoraLocal.Convertir(f.UpdatedAt)),
            new("createdBy", "Creado por", f => f.CreatedBy),
            new("updatedBy", "Modificado por", f => f.UpdatedBy),
        };

        private static readonly string[] PorDefecto = { "subAreaName", "tipoTrabajadorName", "hasLunch", "lunchMinutes", "hasDinner", "dinnerMinutes", "isActive" };

        private readonly IUnitOfWork _uow;
        private readonly IExportService _exportService;
        private readonly IReportSettings _reportSettings;
        private readonly ICurrentUserService _currentUser;

        public ExportSubAreasRefrigeriosQueryHandler(
            IUnitOfWork uow, IExportService exportService,
            IReportSettings reportSettings, ICurrentUserService currentUser)
        {
            _uow = uow;
            _exportService = exportService;
            _reportSettings = reportSettings;
            _currentUser = currentUser;
        }

        public async Task<ExportFileResponse> Handle(ExportSubAreasRefrigeriosQuery request, CancellationToken cancellationToken)
        {
            var formato = request.Format ?? ExportFormat.Excel;
            var query = _uow.Rrhh.Catalogos.SubAreasRefrigerios.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.SubAreaCode.ToLower().Contains(search) ||
                    t.SubArea.Name.ToLower().Contains(search) ||
                    t.TipoTrabajador.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.SubAreaCode).ThenBy(t => t.TipoTrabajadorCode)
                : query.ApplySort(request.SortBy, (request.SortDesc ?? false));

            var proyeccion = sortedQuery.Select(SubAreaRefrigerioProjection.Select);

            var filas = await proyeccion
                .Take(ExportBuilder.MaxFilas(formato) + 1)
                .ToListAsync(cancellationToken);

            return ExportBuilder.Build(
                _exportService, _reportSettings, _currentUser, formato,
                "Refrigerios por subárea", "subareasrefrigerios", filas, Catalogo, request.Columns, PorDefecto,
                ExportBuilder.Filtros(request.Search, request.IsActive));
        }
    }
}
