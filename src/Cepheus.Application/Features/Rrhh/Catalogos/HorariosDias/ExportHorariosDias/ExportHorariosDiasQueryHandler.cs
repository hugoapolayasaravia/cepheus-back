using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.ExportHorariosDias
{
    public class ExportHorariosDiasQueryHandler : IRequestHandler<ExportHorariosDiasQuery, ExportFileResponse>
    {
        private static readonly IReadOnlyList<ExportColumn<HorarioDiaResponse>> Catalogo = new List<ExportColumn<HorarioDiaResponse>>
        {
            new("horarioName", "Horario", f => f.HorarioName),
            new("weekDay", "Día (1=domingo ... 7=sábado)", f => f.WeekDay),
            new("isRestDay", "Día de descanso", f => f.IsRestDay ? "Sí" : "No"),
            new("entryTime", "Entrada", f => f.EntryTime),
            new("exitTime", "Salida", f => f.ExitTime),
            new("lunchStart", "Inicio de almuerzo", f => f.LunchStart),
            new("lunchEnd", "Fin de almuerzo", f => f.LunchEnd),
            new("dinnerStart", "Inicio de cena", f => f.DinnerStart),
            new("dinnerEnd", "Fin de cena", f => f.DinnerEnd),
            new("toleranceMinutes", "Tolerancia de ingreso (minutos)", f => f.ToleranceMinutes),
            new("isActive", "Estado", f => ExportBuilder.Estado(f.IsActive)),
            new("createdAt", "Creado", f => HoraLocal.Convertir(f.CreatedAt)),
            new("updatedAt", "Modificado", f => HoraLocal.Convertir(f.UpdatedAt)),
            new("createdBy", "Creado por", f => f.CreatedBy),
            new("updatedBy", "Modificado por", f => f.UpdatedBy),
        };

        private static readonly string[] PorDefecto = { "horarioName", "weekDay", "isRestDay", "entryTime", "exitTime", "lunchStart", "lunchEnd", "dinnerStart", "dinnerEnd", "toleranceMinutes", "isActive" };

        private readonly IUnitOfWork _uow;
        private readonly IExportService _exportService;
        private readonly IReportSettings _reportSettings;
        private readonly ICurrentUserService _currentUser;

        public ExportHorariosDiasQueryHandler(
            IUnitOfWork uow, IExportService exportService,
            IReportSettings reportSettings, ICurrentUserService currentUser)
        {
            _uow = uow;
            _exportService = exportService;
            _reportSettings = reportSettings;
            _currentUser = currentUser;
        }

        public async Task<ExportFileResponse> Handle(ExportHorariosDiasQuery request, CancellationToken cancellationToken)
        {
            var formato = request.Format ?? ExportFormat.Excel;
            var query = _uow.Rrhh.Catalogos.HorariosDias.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.HorarioCode.ToLower().Contains(search) ||
                    t.Horario.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.HorarioCode).ThenBy(t => t.WeekDay)
                : query.ApplySort(request.SortBy, (request.SortDesc ?? false));

            var proyeccion = sortedQuery.Select(HorarioDiaProjection.Select);

            var filas = await proyeccion
                .Take(ExportBuilder.MaxFilas(formato) + 1)
                .ToListAsync(cancellationToken);

            return ExportBuilder.Build(
                _exportService, _reportSettings, _currentUser, formato,
                "Horarios por día", "horariosdias", filas, Catalogo, request.Columns, PorDefecto,
                ExportBuilder.Filtros(request.Search, request.IsActive));
        }
    }
}
