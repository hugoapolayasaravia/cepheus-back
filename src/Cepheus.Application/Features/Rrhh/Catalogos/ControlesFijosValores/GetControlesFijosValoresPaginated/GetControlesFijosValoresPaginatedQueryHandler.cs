using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.GetControlesFijosValoresPaginated
{
    public class GetControlesFijosValoresPaginatedQueryHandler
        : IRequestHandler<GetControlesFijosValoresPaginatedQuery, PagedResult<ControlFijoValorResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetControlesFijosValoresPaginatedQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<ControlFijoValorResponse>> Handle(
            GetControlesFijosValoresPaginatedQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Rrhh.Catalogos.ControlesFijosValores.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.ControlFijoCode.ToLower().Contains(search) ||
                    t.ControlFijo.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortDesc = request.SortDesc ?? false;
            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 10;

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.ControlFijoCode).ThenByDescending(t => t.ValidFrom)
                : query.ApplySort(request.SortBy, sortDesc);

            var projected = sortedQuery.Select(ControlFijoValorProjection.Select);

            return await projected.ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }
    }
}
