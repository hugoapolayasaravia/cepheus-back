using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.GetFletesTarifaPaginated
{
    public class GetFletesTarifaPaginatedQueryHandler
        : IRequestHandler<GetFletesTarifaPaginatedQuery, PagedResult<FleteTarifaResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetFletesTarifaPaginatedQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<FleteTarifaResponse>> Handle(
            GetFletesTarifaPaginatedQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Facturacion.Catalogos.FletesTarifa.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.FleteCode))
            {
                query = query.Where(t => t.FleteCode == request.FleteCode);
            }

            if (!string.IsNullOrWhiteSpace(request.PlantaCode))
            {
                query = query.Where(t => t.PlantaCode == request.PlantaCode);
            }

            if (!string.IsNullOrWhiteSpace(request.ProductoTipoCode))
            {
                query = query.Where(t => t.ProductoTipoCode == request.ProductoTipoCode);
            }

            if (!string.IsNullOrWhiteSpace(request.ProductoCode))
            {
                query = query.Where(t => t.ProductoCode == request.ProductoCode);
            }

            if (!string.IsNullOrWhiteSpace(request.TransportistaCode))
            {
                query = query.Where(t => t.TransportistaCode == request.TransportistaCode);
            }

            var sortDesc = request.SortDesc ?? false;
            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 10;

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.FleteCode).ThenBy(t => t.PlantaCode)
                       .ThenBy(t => t.ProductoTipoCode).ThenBy(t => t.ProductoCode).ThenBy(t => t.TransportistaCode)
                : query.ApplySort(request.SortBy, sortDesc);

            var projected = sortedQuery.Select(t => new FleteTarifaResponse
            {
                FleteCode = t.FleteCode,
                PlantaCode = t.PlantaCode,
                ProductoTipoCode = t.ProductoTipoCode,
                ProductoCode = t.ProductoCode,
                TransportistaCode = t.TransportistaCode,
                Amount = t.Amount,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                CreatedBy = t.CreatedBy,
                UpdatedBy = t.UpdatedBy,
                RowVersion = t.RowVersion
            });

            return await projected.ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }
    }
}
