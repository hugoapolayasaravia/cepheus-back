using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.Common;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.CreateCotizacionAccion
{
    public class CreateCotizacionAccionCommandHandler
        : IRequestHandler<CreateCotizacionAccionCommand, CotizacionAccionResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _user;

        public CreateCotizacionAccionCommandHandler(IUnitOfWork uow, ICurrentUserService user)
        {
            _uow = uow;
            _user = user;
        }

        public async Task<CotizacionAccionResponse> Handle(
            CreateCotizacionAccionCommand request, CancellationToken cancellationToken)
        {
            var accion = new CotizacionAccion
            {
                NegocioCode = request.NegocioCode.Trim().ToUpperInvariant(),
                Year = request.Year,
                Month = request.Month,
                Code = request.Code.Trim().ToUpperInvariant(),
                Description = request.Description.Trim(),
                ActionDate = DateTime.Now,
                UserLogin = _user.Login ?? _user.Email ?? "SISTEMA",
                Status = request.Status ?? EstadoAccionCotizacion.Generada
            };

            await _uow.Facturacion.Transacciones.CotizacionesAcciones.AddAsync(accion, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return CotizacionAccionResponse.Map(accion);
        }
    }
}
