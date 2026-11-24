using Cepheus.Application.Features.Logistica.Transacciones.Vales.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.Vales.ChangeEstadoVale;

/// <summary>
/// Aprobación del vale: Pendiente -> Aprobado, o Aprobado -> Pendiente (lo desaprueba quien lo aprobó).
/// Procesar, devolver y anular tienen sus propios comandos.
/// </summary>
public sealed record ChangeEstadoValeCommand(
    string PlantaCode,
    string Code,
    string NuevoEstado,
    // «Aprobación por usuario» (legacy dw_8): quien aprueba o desaprueba se identifica con login y clave.
    // Sin credenciales se usa el usuario de la sesión.
    string? AprobadorLogin = null,
    string? AprobadorClave = null) : IRequest<ValeResponse>;
