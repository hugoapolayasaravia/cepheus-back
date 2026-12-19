using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.GetRentaQuintaParametrosPaginated
{
    public class GetRentaQuintaParametrosPaginatedQueryHandler
        : IRequestHandler<GetRentaQuintaParametrosPaginatedQuery, PagedResult<RentaQuintaParametroResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetRentaQuintaParametrosPaginatedQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<RentaQuintaParametroResponse>> Handle(
            GetRentaQuintaParametrosPaginatedQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Rrhh.Catalogos.RentaQuintaParametros.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.Year.ToString().Contains(search) ||
                    t.TipoPlanilla.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortDesc = request.SortDesc ?? false;
            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 10;

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderByDescending(t => t.Year).ThenBy(t => t.TipoPlanillaCode)
                : query.ApplySort(request.SortBy, sortDesc);

            var projected = sortedQuery.Select(RentaQuintaParametroProjection.Select);

            return await projected.ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }
    }
}
