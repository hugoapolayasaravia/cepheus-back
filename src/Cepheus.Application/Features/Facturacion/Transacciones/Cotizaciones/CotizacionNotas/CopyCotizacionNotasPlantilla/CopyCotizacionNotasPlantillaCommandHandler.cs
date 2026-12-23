using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.CreateCotizacionNota;
using Cepheus.Domain.Facturacion.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.CopyCotizacionNotasPlantilla
{
    public class CopyCotizacionNotasPlantillaCommandHandler
        : IRequestHandler<CopyCotizacionNotasPlantillaCommand, List<CotizacionNotaResponse>>
    {
        private readonly IUnitOfWork _uow;

        public CopyCotizacionNotasPlantillaCommandHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<List<CotizacionNotaResponse>> Handle(
            CopyCotizacionNotasPlantillaCommand request, CancellationToken cancellationToken)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();

            await CotizacionNotaRules.EnsureEditableAsync(_uow, negocio, request.Year, request.Month, code, cancellationToken);

            var actuales = await _uow.Facturacion.Transacciones.CotizacionesNotas.Query()
                .Where(n => n.NegocioCode == negocio && n.Year == request.Year
                         && n.Month == request.Month && n.Code == code)
                .ToListAsync(cancellationToken);
            foreach (var n in actuales)
                _uow.Facturacion.Transacciones.CotizacionesNotas.Remove(n);

            var plantillas = await _uow.Facturacion.Catalogos.NotasCotizacionPlantilla.Query()
                .AsNoTracking()
                .Where(p => p.NegocioCode == negocio && p.IsActive)
                .OrderBy(p => p.Code)
                .ToListAsync(cancellationToken);

            var nuevas = new List<CotizacionNota>();
            foreach (var p in plantillas)
            {
                var nota = new CotizacionNota
                {
                    NegocioCode = negocio,
                    Year = request.Year,
                    Month = request.Month,
                    Code = code,
                    Description = p.Description,
                    Option = p.Option
                };
                nuevas.Add(nota);
                await _uow.Facturacion.Transacciones.CotizacionesNotas.AddAsync(nota, cancellationToken);
            }

            await _uow.SaveChangesAsync(cancellationToken);

            return nuevas.OrderBy(n => n.Sequence).Select(CreateCotizacionNotaCommandHandler.Map).ToList();
        }
    }
}
