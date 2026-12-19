using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.GetConceptosAfectacionesPaginated
{
    public class GetConceptosAfectacionesPaginatedQueryHandler
        : IRequestHandler<GetConceptosAfectacionesPaginatedQuery, PagedResult<ConceptoAfectacionResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetConceptosAfectacionesPaginatedQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<ConceptoAfectacionResponse>> Handle(
            GetConceptosAfectacionesPaginatedQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Rrhh.Catalogos.ConceptosAfectaciones.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.ConceptoCode.ToLower().Contains(search) ||
                    t.Concepto.Name.ToLower().Contains(search) ||
                    t.AfectoConcepto.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortDesc = request.SortDesc ?? false;
            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 10;

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.ConceptoCode).ThenBy(t => t.Side)
                : query.ApplySort(request.SortBy, sortDesc);

            var projected = sortedQuery.Select(ConceptoAfectacionProjection.Select);

            return await projected.ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }
    }
}
