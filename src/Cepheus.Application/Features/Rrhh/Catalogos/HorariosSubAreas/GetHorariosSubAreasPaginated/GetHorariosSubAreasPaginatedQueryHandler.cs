using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.GetHorariosSubAreasPaginated
{
    public class GetHorariosSubAreasPaginatedQueryHandler
        : IRequestHandler<GetHorariosSubAreasPaginatedQuery, PagedResult<HorarioSubAreaResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetHorariosSubAreasPaginatedQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<HorarioSubAreaResponse>> Handle(
            GetHorariosSubAreasPaginatedQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Rrhh.Catalogos.HorariosSubAreas.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.SubAreaCode.ToLower().Contains(search) ||
                    t.SubArea.Name.ToLower().Contains(search) ||
                    t.HorarioCode.ToLower().Contains(search) ||
                    t.Horario.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortDesc = request.SortDesc ?? false;
            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 10;

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.SubAreaCode).ThenBy(t => t.HorarioCode)
                : query.ApplySort(request.SortBy, sortDesc);

            var projected = sortedQuery.Select(HorarioSubAreaProjection.Select);

            return await projected.ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }
    }
}
