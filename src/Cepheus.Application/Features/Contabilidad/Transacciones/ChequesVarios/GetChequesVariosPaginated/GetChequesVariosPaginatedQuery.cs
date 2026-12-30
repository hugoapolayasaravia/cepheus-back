using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.GetChequesVariosPaginated
{
    /// <summary>Consulta de cheques varios (legacy w_com_con_cheques_varios): operación, banco, cheque, estado y fechas.</summary>
    public class GetChequesVariosPaginatedQuery : PagedRequest, IRequest<PagedResult<ChequeVarioListItemResponse>>
    {
        public string? Code { get; set; }
        public string? BancoCode { get; set; }
        public string? NumeroCheque { get; set; }
        public string? Glosa { get; set; }
        public EstadoPagoProveedor? Estado { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
    }

    public class GetChequesVariosPaginatedQueryHandler
        : IRequestHandler<GetChequesVariosPaginatedQuery, PagedResult<ChequeVarioListItemResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetChequesVariosPaginatedQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<ChequeVarioListItemResponse>> Handle(
            GetChequesVariosPaginatedQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Contabilidad.Transacciones.ChequesVarios.Query()
                .AsNoTracking()
                .Include(c => c.Banco)
                .AsQueryable();

            if (request.FechaDesde.HasValue && request.FechaHasta.HasValue)
            {
                var desde = request.FechaDesde.Value.Date;
                var hasta = request.FechaHasta.Value.Date;
                query = query.Where(c => c.FechaEmision >= desde && c.FechaEmision <= hasta);
            }

            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                var code = request.Code.Trim();
                query = query.Where(c => c.Code == code);
            }

            if (!string.IsNullOrWhiteSpace(request.BancoCode))
            {
                var banco = request.BancoCode.Trim().ToUpper();
                query = query.Where(c => c.BancoCode == banco);
            }

            if (!string.IsNullOrWhiteSpace(request.NumeroCheque))
            {
                var cheque = request.NumeroCheque.Trim();
                query = query.Where(c => c.NumeroCheque == cheque);
            }

            if (!string.IsNullOrWhiteSpace(request.Glosa))
            {
                var glosa = request.Glosa.Trim();
                query = query.Where(c => c.Glosa.Contains(glosa) || c.PagarA.Contains(glosa));
            }

            if (request.Estado.HasValue)
            {
                var estado = request.Estado.Value;
                query = query.Where(c => c.Estado == estado);
            }

            var sortDesc = request.SortDesc ?? false;
            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 10;

            var sorted = string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderByDescending(c => c.FechaEmision).ThenByDescending(c => c.Code)
                : query.ApplySort(request.SortBy, sortDesc);

            var paged = await sorted.ToPagedResultAsync(pageNumber, pageSize, cancellationToken);

            return new PagedResult<ChequeVarioListItemResponse>
            {
                Items = paged.Items.Select(c => new ChequeVarioListItemResponse
                {
                    Code = c.Code,
                    FechaEmision = c.FechaEmision,
                    NumeroCheque = c.NumeroCheque,
                    BancoCode = c.BancoCode,
                    BancoName = c.Banco?.Name ?? string.Empty,
                    PagarA = c.PagarA,
                    Glosa = c.Glosa,
                    Estado = c.Estado,
                    ComprobanteCajaBancosImpreso = c.ComprobanteCajaBancosImpreso,
                    AsientoCancelacionCode = c.AsientoCancelacionCode,
                    TotalSol = c.TotalSol,
                    TotalDol = c.TotalDol,
                    MonedaCode = c.MonedaCode
                }).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }
    }
}
