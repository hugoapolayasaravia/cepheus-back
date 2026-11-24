using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Logistica.Maestros;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Maestros.EnlaceSubCentros;

// ───────────────────────────────────────────────────────────────────────────────────────────────
// «Enlace de Sub Centro de Costos con Sub Familias / Artículos» (legacy: w_con_enlace_cuentas).
// Define, para cada sub centro de costo, qué subfamilias (o artículos) se cargan a su cuenta contable
// y a qué anexo. Es la pantalla masiva de TSubfamilia_Anexo / TArticulo_Anexo; los CRUD uno a uno ya
// existen en SubFamiliaAnexos y ArticuloAnexos.
// ───────────────────────────────────────────────────────────────────────────────────────────────

public static class EnlaceModo
{
    public const string SubFamilias = "SUBFAMILIAS";
    public const string Articulos = "ARTICULOS";
}

public sealed record EnlaceSubCentroResponse(
    string CentroCostoCode,
    string CentroCostoName,
    string Code,
    string Name,
    string? CuentaCode,
    string? TipoAnexoCode,
    bool Activo);

public sealed record EnlaceItemResponse(
    string Codigo,
    string Nombre,
    // F = familia (solo agrupa, no se enlaza), S = subfamilia, A = artículo.
    string Tipo,
    bool Seleccionable,
    bool Vinculado,
    string? CuentaCode,
    string? CuentaName,
    string? TipoAnexoCode,
    string? TipoAnexoName,
    string? AnexoCode,
    string? AnexoName);

public sealed record EnlaceItemsResponse(IReadOnlyList<EnlaceItemResponse> Items, bool Truncado);

public sealed record EnlaceAnexoResponse(string Code, string Name);

public sealed record GuardarEnlaceResponse(int Agregados, int Actualizados, int Quitados);

public sealed record CopiarEnlaceResponse(int Copiados, int SinAnexoValido);

internal static class EnlaceRules
{
    public static string Norm(string? v) => (v ?? string.Empty).Trim().ToUpperInvariant();

    public static async Task<SubCentroCosto> LoadSubCentroAsync(IUnitOfWork uow, string code, CancellationToken ct)
    {
        var c = Norm(code);
        return await uow.Logistica.Maestros.SubCentrosCosto.Query().AsNoTracking()
            .FirstOrDefaultAsync(s => s.Code == c, ct)
            ?? throw new KeyNotFoundException($"El sub centro de costo {c} no existe.");
    }
}

// ─────────────────────────── Lista de sub centros (panel izquierdo) ───────────────────────────

/// <summary>Legacy: Logi_sp_Listado_Ccosto_SCcosto_Cuenta. Columna: CODIGO, DESSCC, CUENTA o TIPO.</summary>
public sealed record GetEnlaceSubCentrosQuery(string? Columna, string? Dato) : IRequest<List<EnlaceSubCentroResponse>>;

public sealed class GetEnlaceSubCentrosQueryHandler : IRequestHandler<GetEnlaceSubCentrosQuery, List<EnlaceSubCentroResponse>>
{
    private readonly IUnitOfWork _uow;
    public GetEnlaceSubCentrosQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<EnlaceSubCentroResponse>> Handle(GetEnlaceSubCentrosQuery request, CancellationToken ct)
    {
        var columna = EnlaceRules.Norm(request.Columna);
        var dato = (request.Dato ?? string.Empty).Trim();

        var q = _uow.Logistica.Maestros.SubCentrosCosto.Query().AsNoTracking()
            .Where(s => s.CentroCostoCode != null);

        if (dato.Length > 0)
        {
            q = columna switch
            {
                "CODIGO" => q.Where(s => s.Code.StartsWith(dato)),
                "DESSCC" => q.Where(s => s.Name.Contains(dato)),
                "CUENTA" => q.Where(s => s.AccountingAccountCode != null && s.AccountingAccountCode.Contains(dato)),
                // El SP legado filtraba TIPO por la cuenta (error); aquí se filtra por el tipo de anexo.
                "TIPO" => q.Where(s => s.AccountingAttachmentTypeCode != null && s.AccountingAttachmentTypeCode.Contains(dato)),
                _ => q
            };
        }

        return await q
            .OrderBy(s => s.CentroCostoCode).ThenBy(s => s.Code)
            .Select(s => new EnlaceSubCentroResponse(
                s.CentroCostoCode!,
                s.CentroCosto != null ? s.CentroCosto.Name : string.Empty,
                s.Code,
                s.Name,
                s.AccountingAccountCode,
                s.AccountingAttachmentTypeCode,
                s.IsActive))
            .ToListAsync(ct);
    }
}

// ─────────────────────────── Anexos de un tipo (panel central) ───────────────────────────

/// <summary>Legacy: Logi_sp_Listado_Anexos (anexos del tipo, excluyendo los inactivos).</summary>
public sealed record GetEnlaceAnexosQuery(string TipoAnexoCode) : IRequest<List<EnlaceAnexoResponse>>;

public sealed class GetEnlaceAnexosQueryHandler : IRequestHandler<GetEnlaceAnexosQuery, List<EnlaceAnexoResponse>>
{
    private readonly IUnitOfWork _uow;
    public GetEnlaceAnexosQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<EnlaceAnexoResponse>> Handle(GetEnlaceAnexosQuery request, CancellationToken ct)
    {
        var tipo = EnlaceRules.Norm(request.TipoAnexoCode);
        if (tipo.Length == 0) return new List<EnlaceAnexoResponse>();

        return await _uow.Contabilidad.Maestros.Anexos.Query().AsNoTracking()
            .Where(a => a.TipoAnexoCode == tipo && a.IsActive)
            .OrderBy(a => a.Code)
            .Select(a => new EnlaceAnexoResponse(a.Code, a.Name ?? string.Empty))
            .ToListAsync(ct);
    }
}

// ─────────────────────────── Subfamilias / artículos (panel derecho) ───────────────────────────

/// <summary>
/// Legacy: Logi_sp_Listado_Paso. Subfamilias: familias y subfamilias en orden de código, marcadas las ya enlazadas
/// al sub centro. Artículos: los artículos (filtrados por texto, máximo 500) marcados si ya están enlazados.
/// </summary>
public sealed record GetEnlaceItemsQuery(string SubCentroCode, string Modo, string? Texto) : IRequest<EnlaceItemsResponse>;

public sealed class GetEnlaceItemsQueryHandler : IRequestHandler<GetEnlaceItemsQuery, EnlaceItemsResponse>
{
    private const int MaximoArticulos = 500;
    private readonly IUnitOfWork _uow;
    public GetEnlaceItemsQueryHandler(IUnitOfWork uow) => _uow = uow;

    private sealed record Enlace(
        string Codigo, string CuentaCode, string? CuentaName,
        string? TipoCode, string? TipoName, string? AnexoCode, string? AnexoName);

    public async Task<EnlaceItemsResponse> Handle(GetEnlaceItemsQuery request, CancellationToken ct)
    {
        var scc = EnlaceRules.Norm(request.SubCentroCode);
        await EnlaceRules.LoadSubCentroAsync(_uow, scc, ct);

        return EnlaceRules.Norm(request.Modo) == EnlaceModo.Articulos
            ? await ArticulosAsync(scc, request.Texto, ct)
            : await SubFamiliasAsync(scc, ct);
    }

    private async Task<EnlaceItemsResponse> SubFamiliasAsync(string scc, CancellationToken ct)
    {
        var enlaces = (await _uow.Logistica.Maestros.SubFamiliaAnexos.Query().AsNoTracking()
            .Where(x => x.SubCentroCostoCode == scc)
            .Select(x => new Enlace(
                x.SubFamiliaCode,
                x.AccountingAccountCode,
                x.CuentaContable != null ? x.CuentaContable.Name : null,
                x.AccountingAttachmentTypeCode,
                x.TipoAnexo != null ? x.TipoAnexo.Name : null,
                x.AccountingAttachmentCode,
                x.Anexo != null ? x.Anexo.Name : null))
            .ToListAsync(ct))
            .ToDictionary(e => e.Codigo, e => e);

        var familias = await _uow.Logistica.Catalogos.Familias.Query().AsNoTracking()
            .Select(f => new { f.Code, f.Name }).ToListAsync(ct);
        var subfamilias = await _uow.Logistica.Catalogos.SubFamilias.Query().AsNoTracking()
            .Select(s => new { s.Code, s.Name }).ToListAsync(ct);

        var items = new List<EnlaceItemResponse>();
        items.AddRange(familias.Select(f => new EnlaceItemResponse(
            f.Code, f.Name, "F", false, false, null, null, null, null, null, null)));

        foreach (var s in subfamilias)
        {
            enlaces.TryGetValue(s.Code, out var e);
            items.Add(new EnlaceItemResponse(
                s.Code, s.Name, "S", true, e is not null,
                e?.CuentaCode, e?.CuentaName, e?.TipoCode, e?.TipoName, e?.AnexoCode, e?.AnexoName));
        }

        return new EnlaceItemsResponse(items.OrderBy(i => i.Codigo, StringComparer.Ordinal).ToList(), false);
    }

    private async Task<EnlaceItemsResponse> ArticulosAsync(string scc, string? texto, CancellationToken ct)
    {
        var texto2 = (texto ?? string.Empty).Trim();

        var q = _uow.Logistica.Maestros.Articulos.Query().AsNoTracking().AsQueryable();
        if (texto2.Length > 0)
            q = q.Where(a => a.Code.StartsWith(texto2) || a.Name.Contains(texto2));

        var articulos = await q.OrderBy(a => a.Code)
            .Take(MaximoArticulos + 1)
            .Select(a => new { a.Code, a.Name })
            .ToListAsync(ct);

        var truncado = articulos.Count > MaximoArticulos;
        if (truncado) articulos.RemoveAt(articulos.Count - 1);

        var codigos = articulos.Select(a => a.Code).ToList();
        var enlaces = (await _uow.Logistica.Maestros.ArticuloAnexos.Query().AsNoTracking()
            .Where(x => x.SubCentroCostoCode == scc && codigos.Contains(x.ArticuloCode))
            .Select(x => new Enlace(
                x.ArticuloCode,
                x.AccountingAccountCode,
                x.CuentaContable != null ? x.CuentaContable.Name : null,
                x.AccountingAttachmentTypeCode,
                x.TipoAnexo != null ? x.TipoAnexo.Name : null,
                x.AccountingAttachmentCode,
                x.Anexo != null ? x.Anexo.Name : null))
            .ToListAsync(ct))
            .ToDictionary(e => e.Codigo, e => e);

        var items = articulos.Select(a =>
        {
            enlaces.TryGetValue(a.Code, out var e);
            return new EnlaceItemResponse(
                a.Code, a.Name, "A", true, e is not null,
                e?.CuentaCode, e?.CuentaName, e?.TipoCode, e?.TipoName, e?.AnexoCode, e?.AnexoName);
        }).ToList();

        return new EnlaceItemsResponse(items, truncado);
    }
}

// ─────────────────────────── Guardar el enlace (botón OK del legacy) ───────────────────────────

/// <summary>
/// Legacy: botón OK de dw_1 / dw_6. Primero elimina los enlaces desmarcados y luego agrega (o actualiza, como
/// Logi_sp_AgregaTSubFamilia_Anexo / Logi_sp_AgregaTArticulo_Anexo) los marcados con la cuenta y el tipo de anexo del
/// sub centro y el anexo elegido. Todo en una sola transacción.
/// </summary>
public sealed record GuardarEnlaceSubCentroCommand(
    string SubCentroCode,
    string Modo,
    string? AnexoCode,
    List<string>? Agregar,
    List<string>? Quitar) : IRequest<GuardarEnlaceResponse>;

/// <summary>Cuerpo del PUT; el sub centro y el modo vienen en la ruta.</summary>
public sealed record GuardarEnlaceSubCentroRequest(string? AnexoCode, List<string>? Agregar, List<string>? Quitar);

public sealed class GuardarEnlaceSubCentroCommandHandler : IRequestHandler<GuardarEnlaceSubCentroCommand, GuardarEnlaceResponse>
{
    private readonly IUnitOfWork _uow;
    public GuardarEnlaceSubCentroCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<GuardarEnlaceResponse> Handle(GuardarEnlaceSubCentroCommand request, CancellationToken ct)
    {
        var scc = await EnlaceRules.LoadSubCentroAsync(_uow, request.SubCentroCode, ct);
        var modo = EnlaceRules.Norm(request.Modo);
        if (modo != EnlaceModo.SubFamilias && modo != EnlaceModo.Articulos)
            throw new InvalidOperationException("El modo de enlace debe ser SUBFAMILIAS o ARTICULOS.");

        var agregar = (request.Agregar ?? new()).Select(EnlaceRules.Norm).Where(x => x.Length > 0).Distinct().ToList();
        var quitar = (request.Quitar ?? new()).Select(EnlaceRules.Norm).Where(x => x.Length > 0).Distinct().ToList();
        agregar = agregar.Except(quitar).ToList();

        if (agregar.Count == 0 && quitar.Count == 0)
            return new GuardarEnlaceResponse(0, 0, 0);

        if (!scc.IsActive)
            throw new InvalidOperationException($"El sub centro de costo {scc.Code} se encuentra inactivo.");

        var tipo = string.IsNullOrWhiteSpace(scc.AccountingAttachmentTypeCode) ? null : scc.AccountingAttachmentTypeCode.Trim();
        string? anexo = null;

        if (agregar.Count > 0)
        {
            if (string.IsNullOrWhiteSpace(scc.AccountingAccountCode))
                throw new InvalidOperationException(
                    $"El sub centro de costo {scc.Code} no tiene cuenta contable: asígnela antes de enlazar.");

            if (tipo is not null)
            {
                anexo = EnlaceRules.Norm(request.AnexoCode);
                var anexos = await _uow.Contabilidad.Maestros.Anexos.Query().AsNoTracking()
                    .Where(a => a.TipoAnexoCode == tipo && a.IsActive)
                    .Select(a => a.Code).ToListAsync(ct);

                if (anexo.Length == 0)
                {
                    if (anexos.Count > 0)
                        throw new InvalidOperationException("Seleccione el anexo con el que se enlazarán los elementos marcados.");
                    anexo = null;
                }
                else if (!anexos.Contains(anexo, StringComparer.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException($"El anexo {anexo} no existe o está inactivo para el tipo de anexo {tipo}.");
                }
            }
        }

        var cuenta = scc.AccountingAccountCode?.Trim();
        var resultado = modo == EnlaceModo.SubFamilias
            ? await GuardarSubFamiliasAsync(scc.Code, agregar, quitar, cuenta, tipo, anexo, ct)
            : await GuardarArticulosAsync(scc.Code, agregar, quitar, cuenta, tipo, anexo, ct);

        await _uow.SaveChangesAsync(ct);
        return resultado;
    }

    private async Task<GuardarEnlaceResponse> GuardarSubFamiliasAsync(
        string scc, List<string> agregar, List<string> quitar, string? cuenta, string? tipo, string? anexo, CancellationToken ct)
    {
        var existentes = await _uow.Logistica.Maestros.SubFamiliaAnexos.Query()
            .Where(x => x.SubCentroCostoCode == scc && (agregar.Contains(x.SubFamiliaCode) || quitar.Contains(x.SubFamiliaCode)))
            .ToListAsync(ct);

        var quitados = 0;
        foreach (var e in existentes.Where(x => quitar.Contains(x.SubFamiliaCode)))
        {
            _uow.Logistica.Maestros.SubFamiliaAnexos.Remove(e);
            quitados++;
        }

        int agregados = 0, actualizados = 0;
        if (agregar.Count > 0)
        {
            var validas = await _uow.Logistica.Catalogos.SubFamilias.Query().AsNoTracking()
                .Where(s => agregar.Contains(s.Code)).Select(s => s.Code).ToListAsync(ct);
            var invalidas = agregar.Except(validas).ToList();
            if (invalidas.Count > 0)
                throw new InvalidOperationException($"Subfamilia(s) inexistente(s): {string.Join(", ", invalidas)}.");

            foreach (var code in agregar)
            {
                var actual = existentes.FirstOrDefault(x => x.SubFamiliaCode == code);
                if (actual is null)
                {
                    await _uow.Logistica.Maestros.SubFamiliaAnexos.AddAsync(new SubFamiliaAnexo
                    {
                        SubCentroCostoCode = scc,
                        SubFamiliaCode = code,
                        AccountingAccountCode = cuenta!,
                        AccountingAttachmentTypeCode = tipo,
                        AccountingAttachmentCode = anexo
                    }, ct);
                    agregados++;
                }
                else
                {
                    actual.AccountingAccountCode = cuenta!;
                    actual.AccountingAttachmentTypeCode = tipo;
                    actual.AccountingAttachmentCode = anexo;
                    actualizados++;
                }
            }
        }

        return new GuardarEnlaceResponse(agregados, actualizados, quitados);
    }

    private async Task<GuardarEnlaceResponse> GuardarArticulosAsync(
        string scc, List<string> agregar, List<string> quitar, string? cuenta, string? tipo, string? anexo, CancellationToken ct)
    {
        var existentes = await _uow.Logistica.Maestros.ArticuloAnexos.Query()
            .Where(x => x.SubCentroCostoCode == scc && (agregar.Contains(x.ArticuloCode) || quitar.Contains(x.ArticuloCode)))
            .ToListAsync(ct);

        var quitados = 0;
        foreach (var e in existentes.Where(x => quitar.Contains(x.ArticuloCode)))
        {
            _uow.Logistica.Maestros.ArticuloAnexos.Remove(e);
            quitados++;
        }

        int agregados = 0, actualizados = 0;
        if (agregar.Count > 0)
        {
            var validos = await _uow.Logistica.Maestros.Articulos.Query().AsNoTracking()
                .Where(a => agregar.Contains(a.Code)).Select(a => a.Code).ToListAsync(ct);
            var invalidos = agregar.Except(validos).ToList();
            if (invalidos.Count > 0)
                throw new InvalidOperationException($"Artículo(s) inexistente(s): {string.Join(", ", invalidos)}.");

            foreach (var code in agregar)
            {
                var actual = existentes.FirstOrDefault(x => x.ArticuloCode == code);
                if (actual is null)
                {
                    await _uow.Logistica.Maestros.ArticuloAnexos.AddAsync(new ArticuloAnexo
                    {
                        SubCentroCostoCode = scc,
                        ArticuloCode = code,
                        AccountingAccountCode = cuenta!,
                        AccountingAttachmentTypeCode = tipo,
                        AccountingAttachmentCode = anexo
                    }, ct);
                    agregados++;
                }
                else
                {
                    actual.AccountingAccountCode = cuenta!;
                    actual.AccountingAttachmentTypeCode = tipo;
                    actual.AccountingAttachmentCode = anexo;
                    actualizados++;
                }
            }
        }

        return new GuardarEnlaceResponse(agregados, actualizados, quitados);
    }
}

// ─────────────────────────── Copiar enlaces de otro sub centro ───────────────────────────

/// <summary>
/// Legacy: menú «Copiar Enlaces de Sub Centro de Costos» → Logi_sp_Actualiza_Enlace_SubFamilia_Anexo(@Scc_Ori, @Scc_Des).
/// Copia al sub centro destino todas las subfamilias enlazadas del origen, con la cuenta y el tipo de anexo del destino
/// y el código de anexo del origen. Solo subfamilias (los enlaces por artículo no se copian).
/// </summary>
public sealed record CopiarEnlaceSubCentroCommand(string Destino, string Origen) : IRequest<CopiarEnlaceResponse>;

public sealed class CopiarEnlaceSubCentroCommandHandler : IRequestHandler<CopiarEnlaceSubCentroCommand, CopiarEnlaceResponse>
{
    private readonly IUnitOfWork _uow;
    public CopiarEnlaceSubCentroCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<CopiarEnlaceResponse> Handle(CopiarEnlaceSubCentroCommand request, CancellationToken ct)
    {
        var destino = await EnlaceRules.LoadSubCentroAsync(_uow, request.Destino, ct);
        var origen = await EnlaceRules.LoadSubCentroAsync(_uow, request.Origen, ct);

        if (string.Equals(destino.Code, origen.Code, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("El sub centro de origen debe ser distinto del destino.");
        if (!origen.IsActive)
            throw new InvalidOperationException($"El sub centro de costo {origen.Code} se encuentra inactivo.");
        if (!destino.IsActive)
            throw new InvalidOperationException($"El sub centro de costo {destino.Code} se encuentra inactivo.");
        if (string.IsNullOrWhiteSpace(destino.AccountingAccountCode))
            throw new InvalidOperationException($"El sub centro de costo {destino.Code} no tiene cuenta contable.");

        var delOrigen = await _uow.Logistica.Maestros.SubFamiliaAnexos.Query().AsNoTracking()
            .Where(x => x.SubCentroCostoCode == origen.Code)
            .Select(x => new { x.SubFamiliaCode, x.AccountingAttachmentCode })
            .ToListAsync(ct);

        if (delOrigen.Count == 0)
            throw new InvalidOperationException($"El sub centro de costo {origen.Code} no tiene enlaces con subfamilias.");

        var cuenta = destino.AccountingAccountCode.Trim();
        var tipo = string.IsNullOrWhiteSpace(destino.AccountingAttachmentTypeCode) ? null : destino.AccountingAttachmentTypeCode.Trim();

        var anexosValidos = tipo is null
            ? new HashSet<string>()
            : (await _uow.Contabilidad.Maestros.Anexos.Query().AsNoTracking()
                .Where(a => a.TipoAnexoCode == tipo).Select(a => a.Code).ToListAsync(ct))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var existentes = await _uow.Logistica.Maestros.SubFamiliaAnexos.Query()
            .Where(x => x.SubCentroCostoCode == destino.Code).ToListAsync(ct);

        int copiados = 0, sinAnexo = 0;
        foreach (var o in delOrigen)
        {
            string? anexo = null;
            if (tipo is not null)
            {
                if (!string.IsNullOrWhiteSpace(o.AccountingAttachmentCode) && anexosValidos.Contains(o.AccountingAttachmentCode.Trim()))
                    anexo = o.AccountingAttachmentCode.Trim();
                else
                    sinAnexo++;
            }

            var actual = existentes.FirstOrDefault(x => x.SubFamiliaCode == o.SubFamiliaCode);
            if (actual is null)
            {
                await _uow.Logistica.Maestros.SubFamiliaAnexos.AddAsync(new SubFamiliaAnexo
                {
                    SubCentroCostoCode = destino.Code,
                    SubFamiliaCode = o.SubFamiliaCode,
                    AccountingAccountCode = cuenta,
                    AccountingAttachmentTypeCode = tipo,
                    AccountingAttachmentCode = anexo
                }, ct);
            }
            else
            {
                actual.AccountingAccountCode = cuenta;
                actual.AccountingAttachmentTypeCode = tipo;
                actual.AccountingAttachmentCode = anexo;
            }
            copiados++;
        }

        await _uow.SaveChangesAsync(ct);
        return new CopiarEnlaceResponse(copiados, sinAnexo);
    }
}
