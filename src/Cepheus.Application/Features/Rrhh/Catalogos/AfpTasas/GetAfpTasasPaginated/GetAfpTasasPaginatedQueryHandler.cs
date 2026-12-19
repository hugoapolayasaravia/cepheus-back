using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.GetAfpTasasPaginated
{
    public class GetAfpTasasPaginatedQueryHandler
        : IRequestHandler<GetAfpTasasPaginatedQuery, PagedResult<AfpTasaResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetAfpTasasPaginatedQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<AfpTasaResponse>> Handle(
            GetAfpTasasPaginatedQuery request, CancellationToken cancellationToken)
        {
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

            var sortDesc = request.SortDesc ?? false;
            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 10;

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.AfpCode).ThenByDescending(t => t.ValidFrom)
                : query.ApplySort(request.SortBy, sortDesc);

            var projected = sortedQuery.Select(AfpTasaProjection.Select);

            return await projected.ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }
    }
}
