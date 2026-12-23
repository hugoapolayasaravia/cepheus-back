using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.Common
{
    public class CotizacionAccionResponse
    {
        public string NegocioCode { get; set; } = default!;
        public string Year { get; set; } = default!;
        public string Month { get; set; } = default!;
        public string Code { get; set; } = default!;
        public int Sequence { get; set; }
        public string Description { get; set; } = default!;
        public DateTime ActionDate { get; set; }
        public string UserLogin { get; set; } = default!;
        public EstadoAccionCotizacion Status { get; set; }
        public string StatusName { get; set; } = default!;
        public byte[] RowVersion { get; set; } = default!;

        internal static CotizacionAccionResponse Map(CotizacionAccion a) => new()
        {
            NegocioCode = a.NegocioCode,
            Year = a.Year,
            Month = a.Month,
            Code = a.Code,
            Sequence = a.Sequence,
            Description = a.Description,
            ActionDate = a.ActionDate,
            UserLogin = a.UserLogin,
            Status = a.Status,
            StatusName = a.Status == EstadoAccionCotizacion.Terminada ? "Terminada" : "Generada",
            RowVersion = a.RowVersion
        };
    }
}
