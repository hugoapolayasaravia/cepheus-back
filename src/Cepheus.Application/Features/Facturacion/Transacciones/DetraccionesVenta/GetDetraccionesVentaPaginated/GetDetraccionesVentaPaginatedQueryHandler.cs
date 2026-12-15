using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GetDetraccionesVentaPaginated
{
    public class GetDetraccionesVentaPaginatedQueryHandler
        : IRequestHandler<GetDetraccionesVentaPaginatedQuery, PagedResult<DetraccionVentaResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetDetraccionesVentaPaginatedQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<DetraccionVentaResponse>> Handle(
            GetDetraccionesVentaPaginatedQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Facturacion.Transacciones.DetraccionesVenta.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Year))
            {
                var year = request.Year.Trim();
                query = query.Where(x => x.Year == year);
            }

            if (!string.IsNullOrWhiteSpace(request.LotNumber))
            {
                var lot = request.LotNumber.Trim();
                query = query.Where(x => x.LotNumber == lot);
            }

            if (request.ProcessDate.HasValue)
            {
                var day = request.ProcessDate.Value.Date;
                query = query.Where(x => x.ProcessDate == day);
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                if (!System.Enum.TryParse<EstadoDetraccionVenta>(request.Status.Trim(), true, out var status)
                    || !System.Enum.IsDefined(typeof(EstadoDetraccionVenta), status))
                {
                    throw new InvalidOperationException(
                        $"El estado debe ser uno de: {string.Join(", ", System.Enum.GetNames(typeof(EstadoDetraccionVenta)))}.");
                }

                query = query.Where(x => x.Status == status);
            }

            var sortDesc = request.SortDesc ?? false;
            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 10;

            var sorted = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderByDescending(x => x.Year).ThenByDescending(x => x.LotNumber)
                : query.ApplySort(request.SortBy, sortDesc);

            return await sorted.Select(x => new DetraccionVentaResponse
                {
                    Year = x.Year,
                    LotNumber = x.LotNumber,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    ProcessDate = x.ProcessDate,
                    PaymentDate = x.PaymentDate,
                    Series1 = x.Series1,
                    Series2 = x.Series2,
                    Percentage = x.Percentage,
                    DocumentCount = x.DocumentCount,
                    TotalSol = x.TotalSol,
                    StatusCode = (int)x.Status,
                    Status = x.Status.ToString(),
                    CreatedBy = x.CreatedBy,
                    RowVersion = x.RowVersion
                })
                .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }
    }
}
