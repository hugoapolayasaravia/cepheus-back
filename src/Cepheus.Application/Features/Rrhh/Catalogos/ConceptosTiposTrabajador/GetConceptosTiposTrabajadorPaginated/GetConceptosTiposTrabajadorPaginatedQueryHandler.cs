using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.GetConceptosTiposTrabajadorPaginated
{
    public class GetConceptosTiposTrabajadorPaginatedQueryHandler
        : IRequestHandler<GetConceptosTiposTrabajadorPaginatedQuery, PagedResult<ConceptoTipoTrabajadorResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetConceptosTiposTrabajadorPaginatedQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<ConceptoTipoTrabajadorResponse>> Handle(
            GetConceptosTiposTrabajadorPaginatedQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Rrhh.Catalogos.ConceptosTiposTrabajador.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(t =>
                    t.TipoTrabajadorCode.ToLower().Contains(search) ||
                    t.TipoTrabajador.Name.ToLower().Contains(search) ||
                    t.ConceptoCode.ToLower().Contains(search) ||
                    t.Concepto.Name.ToLower().Contains(search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            var sortDesc = request.SortDesc ?? false;
            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 10;

            var sortedQuery = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(t => t.TipoTrabajadorCode).ThenBy(t => t.SortOrder)
                : query.ApplySort(request.SortBy, sortDesc);

            var projected = sortedQuery.Select(ConceptoTipoTrabajadorProjection.Select);

            return await projected.ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
        }
    }
}
