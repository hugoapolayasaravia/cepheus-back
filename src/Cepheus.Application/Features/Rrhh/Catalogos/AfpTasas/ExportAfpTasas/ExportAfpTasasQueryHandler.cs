using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.ExportAfpTasas
{
    public class ExportAfpTasasQueryHandler : IRequestHandler<ExportAfpTasasQuery, ExportFileResponse>
    {
        private static readonly IReadOnlyList<ExportColumn<AfpTasaResponse>> Catalogo = new List<ExportColumn<AfpTasaResponse>>
        {
            new("afpName", "AFP", f => f.AfpName),
            new("validFrom", "Vigente desde", f => f.ValidFrom.ToString("dd/MM/yyyy")),
            new("validTo", "Vigente hasta", f => f.ValidTo?.ToString("dd/MM/yyyy")),
            new("mandatoryContribution", "Aporte obligatorio (%)", f => f.MandatoryContribution),
            new("disabilityInsurance", "Seguro de invalidez (%)", f => f.DisabilityInsurance),
            new("variableCommission", "Comisión variable (%)", f => f.VariableCommission),
            new("fixedCommission", "Comisión fija (monto)", f => f.FixedCommission),
            new("balanceCommission", "Comisión sobre saldo (%)", f => f.BalanceCommission),
            new("isActive", "Estado", f => ExportBuilder.Estado(f.IsActive)),
            new("createdAt", "Creado", f => HoraLocal.Convertir(f.CreatedAt)),
            new("updatedAt", "Modificado", f => HoraLocal.Convertir(f.UpdatedAt)),
            new("createdBy", "Creado por", f => f.CreatedBy),
            new("updatedBy", "Modificado por", f => f.UpdatedBy),
        };

        private static readonly string[] PorDefecto = { "afpName", "validFrom", "validTo", "mandatoryContribution", "disabilityInsurance", "variableCommission", "fixedCommission", "balanceCommission", "isActive" };

        private readonly IUnitOfWork _uow;
        private readonly IExportService _exportService;
        private readonly IReportSettings _reportSettings;
        private readonly ICurrentUserService _currentUser;

        public ExportAfpTasasQueryHandler(
            IUnitOfWork uow, IExportService exportService,
            IReportSettings reportSettings, ICurrentUserService currentUser)
        {
            _uow = uow;
            _exportService = exportService;
            _reportSettings = reportSettings;
            _currentUser = currentUser;
        }

        public async Task<ExportFileResponse> Handle(ExportAfpTasasQuery request, CancellationToken cancellationToken)
        {
            var formato = request.Format ?? ExportFormat.Excel;
            var query = _uow.Rrhh.Catalogos.AfpTasas.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.AfpCode.ToLower().Contains(search) ||
                    t.Afp.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.AfpCode).ThenByDescending(t => t.ValidFrom)
                : query.ApplySort(request.SortBy, (request.SortDesc ?? false));

            var proyeccion = sortedQuery.Select(AfpTasaProjection.Select);

            var filas = await proyeccion
                .Take(ExportBuilder.MaxFilas(formato) + 1)
                .ToListAsync(cancellationToken);

            return ExportBuilder.Build(
                _exportService, _reportSettings, _currentUser, formato,
                "Tasas de AFP", "afptasas", filas, Catalogo, request.Columns, PorDefecto,
                ExportBuilder.Filtros(request.Search, request.IsActive));
        }
    }
}
