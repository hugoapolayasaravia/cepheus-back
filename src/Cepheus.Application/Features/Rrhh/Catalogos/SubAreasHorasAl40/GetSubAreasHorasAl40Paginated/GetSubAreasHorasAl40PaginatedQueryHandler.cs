using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.GetSubAreasHorasAl40Paginated
{
    public class GetSubAreasHorasAl40PaginatedQueryHandler
        : IRequestHandler<GetSubAreasHorasAl40PaginatedQuery, PagedResult<SubAreaHoraAl40Response>>
    {
        private readonly IUnitOfWork _uow;

        public GetSubAreasHorasAl40PaginatedQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<SubAreaHoraAl40Response>> Handle(
            GetSubAreasHorasAl40PaginatedQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Rrhh.Catalogos.SubAreasHorasAl40.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.SubAreaCode.ToLower().Contains(search) ||
                    t.SubArea.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortDesc = request.SortDesc ?? false;
            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 10;

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.SubAreaCode)
                : query.ApplySort(request.SortBy, sortDesc);

            var projected = sortedQuery.Select(SubAreaHoraAl40Projection.Select);

            return await projected.ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }
    }
}
