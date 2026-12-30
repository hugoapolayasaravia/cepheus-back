using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.GetDetraccionesDisponiblesChequeVario
{
    public class DetraccionDisponibleResponse
    {
        public string Year { get; set; } = default!;
        public string Period { get; set; } = default!;
        public string LotNumber { get; set; } = default!;
        public string Codigo { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? DepositDate { get; set; }
        public decimal TotalSol { get; set; }
        public string Estado { get; set; } = default!;
    }

    /// <summary>Legacy COM_SP_BUS_DETRACCION_COM: lotes de detracción de adquiriente que aún no están anexados a un cheque.</summary>
    public record GetDetraccionesDisponiblesChequeVarioQuery(string? Year, string? Period, string? LotNumber)
        : IRequest<List<DetraccionDisponibleResponse>>;

    public class GetDetraccionesDisponiblesChequeVarioQueryHandler
        : IRequestHandler<GetDetraccionesDisponiblesChequeVarioQuery, List<DetraccionDisponibleResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetDetraccionesDisponiblesChequeVarioQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<DetraccionDisponibleResponse>> Handle(
            GetDetraccionesDisponiblesChequeVarioQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Contabilidad.Transacciones.Detracciones.Query().AsNoTracking()
                .Where(d => d.ChequeCode == null || d.ChequeCode == "");

            if (!string.IsNullOrWhiteSpace(request.Year))
            {
                var y = request.Year.Trim();
                query = query.Where(d => d.Year == y);
            }

            if (!string.IsNullOrWhiteSpace(request.Period))
            {
                var p = request.Period.Trim().PadLeft(2, '0');
                query = query.Where(d => d.Period == p);
            }

            if (!string.IsNullOrWhiteSpace(request.LotNumber))
            {
                var l = request.LotNumber.Trim().PadLeft(4, '0');
                query = query.Where(d => d.LotNumber == l);
            }

            var rows = await query
                .OrderByDescending(d => d.Year).ThenByDescending(d => d.Period).ThenByDescending(d => d.LotNumber)
                .Take(200)
                .ToListAsync(cancellationToken);

            return rows.Select(d => new DetraccionDisponibleResponse
            {
                Year = d.Year,
                Period = d.Period,
                LotNumber = d.LotNumber,
                Codigo = d.Year + d.Period + d.LotNumber,
                StartDate = d.StartDate,
                EndDate = d.EndDate,
                DepositDate = d.DepositDate,
                TotalSol = d.TotalSol,
                Estado = d.Status.ToString()
            }).ToList();
        }
    }
}
