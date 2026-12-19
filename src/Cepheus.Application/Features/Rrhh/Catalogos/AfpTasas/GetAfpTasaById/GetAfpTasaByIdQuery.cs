using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.GetAfpTasaById
{
    public record GetAfpTasaByIdQuery(int Id) : IRequest<AfpTasaResponse>;
}
