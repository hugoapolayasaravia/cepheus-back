using System.Globalization;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Config.GetPlaniConfig;
using Cepheus.Domain.Logistica.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Config.UpdatePlaniConfig;

public sealed class UpdatePlaniConfigCommandHandler : IRequestHandler<UpdatePlaniConfigCommand, PlaniConfigResponse>
{
    private readonly IUnitOfWork _uow;

    public UpdatePlaniConfigCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<PlaniConfigResponse> Handle(UpdatePlaniConfigCommand request, CancellationToken ct)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        var valor = request.Valor.Trim();

        var config = await _uow.Logistica.Transacciones.PlaniConfigs.Query()
            .FirstOrDefaultAsync(c => c.Code == code, ct)
            ?? throw new KeyNotFoundException($"El parámetro {code} no existe.");

        if (!config.Editable)
            throw new InvalidOperationException($"El parámetro {code} no es editable.");

        Validar(config.TipoDato, code, valor);

        config.Valor = valor;
        await _uow.SaveChangesAsync(ct);

        return new PlaniConfigResponse(config.Code, config.Descripcion, config.Valor, config.TipoDato, config.Grupo, config.Editable);
    }

    private static void Validar(string tipoDato, string code, string valor)
    {
        switch (tipoDato.Trim().ToLowerInvariant())
        {
            case "int":
                if (!int.TryParse(valor, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                    throw new InvalidOperationException($"El parámetro {code} debe ser un número entero.");
                break;
            case "char":
                if (valor.Length != 1)
                    throw new InvalidOperationException($"El parámetro {code} debe ser un solo carácter.");
                break;
            case "decimal":
                if (!decimal.TryParse(valor, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
                    throw new InvalidOperationException($"El parámetro {code} debe ser un número (use punto decimal).");
                break;
        }

        if ((code == "USAR_CIERRE" || code == "FALLBACK_STOCK_PLT")
            && !valor.Equals("S", StringComparison.OrdinalIgnoreCase) && !valor.Equals("N", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"El parámetro {code} solo admite S o N.");

        if (code == PlaniConfigCodes.PoliticaOutlier
            && !System.Enum.TryParse<PoliticaOutlier>(valor, ignoreCase: true, out _))
            throw new InvalidOperationException("La política de valores extremos debe ser A, B, C o D.");

        // El promedio de 12 meses necesita al menos 12 meses de historia.
        if (code == PlaniConfigCodes.MesesHistoria
            && (!int.TryParse(valor, out var meses) || meses < 12 || meses > 36))
            throw new InvalidOperationException("Los meses de historia deben estar entre 12 y 36.");
    }
}
