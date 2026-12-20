using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.GetSubAreasRefrigeriosPaginated
{
    public class GetSubAreasRefrigeriosPaginatedQueryHandler
        : IRequestHandler<GetSubAreasRefrigeriosPaginatedQuery, PagedResult<SubAreaRefrigerioResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetSubAreasRefrigeriosPaginatedQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<SubAreaRefrigerioResponse>> Handle(
            GetSubAreasRefrigeriosPaginatedQuery request, CancellationToken cancellationToken)
        {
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

            var sortDesc = request.SortDesc ?? false;
            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 10;

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.SubAreaCode).ThenBy(t => t.TipoTrabajadorCode)
                : query.ApplySort(request.SortBy, sortDesc);

            var projected = sortedQuery.Select(SubAreaRefrigerioProjection.Select);

            return await projected.ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }
    }
}
