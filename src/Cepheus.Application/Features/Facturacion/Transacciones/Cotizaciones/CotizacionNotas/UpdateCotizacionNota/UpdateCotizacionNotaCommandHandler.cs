using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.CreateCotizacionNota;
using Cepheus.Domain.Facturacion.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.UpdateCotizacionNota
{
    public class UpdateCotizacionNotaCommandHandler : IRequestHandler<UpdateCotizacionNotaCommand, CotizacionNotaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateCotizacionNotaCommandHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<CotizacionNotaResponse> Handle(UpdateCotizacionNotaCommand request, CancellationToken cancellationToken)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();

            await CotizacionNotaRules.EnsureEditableAsync(_uow, negocio, request.Year, request.Month, code, cancellationToken);

            var current = await _uow.Facturacion.Transacciones.CotizacionesNotas.Query().AsNoTracking()
                .FirstOrDefaultAsync(n => n.NegocioCode == negocio && n.Year == request.Year
                                       && n.Month == request.Month && n.Code == code && n.Sequence == request.Sequence,
                                     cancellationToken)
                ?? throw new KeyNotFoundException(
                    $"Nota {request.Sequence} de la cotización {negocio}/{request.Year}/{request.Month}/{code} no encontrada.");

            var nota = new CotizacionNota
            {
                NegocioCode = negocio,
                Year = request.Year,
                Month = request.Month,
                Code = code,
                Sequence = current.Sequence,
                Description = request.Description.Trim(),
                Option = request.Option,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Facturacion.Transacciones.CotizacionesNotas.Update(nota);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "La nota fue modificada por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return CreateCotizacionNotaCommandHandler.Map(nota);
        }
    }
}
