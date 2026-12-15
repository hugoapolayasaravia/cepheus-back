using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Mantenimiento.Transacciones.OrdenesTrabajo.OTResponsables.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.OrdenesTrabajo.OTResponsables.GetOTObreros
{
    public class GetOTObrerosQueryHandler :
        IRequestHandler<GetOTObrerosQuery, PagedResult<OTObreroResponse>>,
        IRequestHandler<GetOTObreroByCodeQuery, OTObreroResponse?>
    {
        private readonly IUnitOfWork _uow;

        public GetOTObrerosQueryHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<PagedResult<OTObreroResponse>> Handle(GetOTObrerosQuery request, CancellationToken ct)
        {
            var q = OTObreroReader.Query(_uow);
            var s = request.Search?.Trim().ToUpperInvariant();
            if (!string.IsNullOrEmpty(s))
                q = q.Where(o => o.Code.ToUpper().Contains(s) || o.Nombre.ToUpper().Contains(s));

            var page = Math.Max(1, request.PageNumber);
            var size = Math.Clamp(request.PageSize, 1, 50);
            var total = await q.CountAsync(ct);
            var items = await q.OrderBy(o => o.Nombre).Skip((page - 1) * size).Take(size).ToListAsync(ct);
            return PagedResult<OTObreroResponse>.Create(items, total, page, size);
        }

        public async Task<OTObreroResponse?> Handle(GetOTObreroByCodeQuery request, CancellationToken ct)
        {
            var code = request.Code.Trim().ToUpperInvariant();
            return await OTObreroReader.Query(_uow).FirstOrDefaultAsync(o => o.Code == code, ct);
        }
    }
}
