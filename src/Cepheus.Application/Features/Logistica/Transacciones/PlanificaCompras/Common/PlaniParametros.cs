using System.Globalization;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Logistica.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;

/// <summary>Códigos de los parámetros de pln_config que lee el motor.</summary>
public static class PlaniConfigCodes
{
    public const string FactorColchonDefault = "FACTOR_COLCHON_DEFAULT";
    public const string DiasMes = "DIAS_MES";
    public const string MesesHistoria = "MESES_HISTORIA";
    public const string NumComprasLeadTime = "NUM_COMPRAS_LT";
    public const string PoliticaOutlier = "POLITICA_OUTLIER";
    public const string MesesCobertura = "MESES_COBERTURA";
    public const string MesesMinimo = "MESES_MINIMO";
    public const string LeadTimeDefaultDias = "LEAD_TIME_DEFAULT_DIAS";
    public const string FactorStockMaxA = "FACTOR_STK_MAX_A";
    public const string FactorStockMaxB = "FACTOR_STK_MAX_B";
    public const string FactorStockMaxC = "FACTOR_STK_MAX_C";
    public const string FamiliasExcluidas = "FAMILIAS_EXCLUIDAS";
    public const string AbcCorteA = "ABC_CORTE_A";
    public const string AbcCorteB = "ABC_CORTE_B";
    public const string NivelServicio = "NIVEL_SERVICIO";
    public const string Z90 = "Z_90";
    public const string Z95 = "Z_95";
    public const string Z975 = "Z_97_5";
    public const string Z99 = "Z_99";
}

/// <summary>
/// Parámetros de la planificación, leídos una sola vez por corrida.
/// Reemplaza a pln_fn_get_parametro, pln_fn_get_parametro_dec y pln_fn_get_factor_abc
/// (los factores ABC de stock máximo salían de log_sic_parametros; ahora son parámetros de pln_config).
/// Si un parámetro falta o no es numérico se usa el valor por defecto del legacy.
/// </summary>
public sealed record PlaniParametros(
    decimal DiasMes,
    decimal FactorColchonDefault,
    int MesesHistoria,
    int NumComprasLeadTime,
    PoliticaOutlier Politica,
    decimal MesesCobertura,
    decimal MesesMinimo,
    decimal LeadTimeDefaultDias,
    decimal FactorStockMaxA,
    decimal FactorStockMaxB,
    decimal FactorStockMaxC,
    decimal AbcCorteA,
    decimal AbcCorteB,
    decimal NivelServicio,
    decimal Z90,
    decimal Z95,
    decimal Z975,
    decimal Z99,
    IReadOnlyCollection<string> FamiliasExcluidas)
{
    public decimal FactorStockMax(AbcClass? abc) => abc switch
    {
        AbcClass.A => FactorStockMaxA,
        AbcClass.B => FactorStockMaxB,
        AbcClass.C => FactorStockMaxC,
        _ => 1m
    };

    public static async Task<PlaniParametros> CargarAsync(IUnitOfWork uow, CancellationToken ct)
    {
        var valores = await uow.Logistica.Transacciones.PlaniConfigs.Query().AsNoTracking()
            .ToDictionaryAsync(c => c.Code, c => c.Valor, StringComparer.OrdinalIgnoreCase, ct);

        decimal Dec(string code, decimal def) =>
            valores.TryGetValue(code, out var v)
            && decimal.TryParse(v, NumberStyles.Number, CultureInfo.InvariantCulture, out var n)
                ? n : def;

        var politica = valores.TryGetValue(PlaniConfigCodes.PoliticaOutlier, out var pol)
                       && System.Enum.TryParse<PoliticaOutlier>(pol?.Trim(), ignoreCase: true, out var parsed)
            ? parsed
            : PoliticaOutlier.C;

        var excluidas = PlaniRules.ParseCsv(
            valores.TryGetValue(PlaniConfigCodes.FamiliasExcluidas, out var fam) ? fam : "50")
            ?? new HashSet<string>();

        var diasMes = Dec(PlaniConfigCodes.DiasMes, 30m);

        return new PlaniParametros(
            DiasMes: diasMes > 0 ? diasMes : 30m,
            FactorColchonDefault: Dec(PlaniConfigCodes.FactorColchonDefault, 20m),
            MesesHistoria: (int)Dec(PlaniConfigCodes.MesesHistoria, 12m),
            NumComprasLeadTime: (int)Dec(PlaniConfigCodes.NumComprasLeadTime, 10m),
            Politica: politica,
            MesesCobertura: Dec(PlaniConfigCodes.MesesCobertura, 2m),
            MesesMinimo: Dec(PlaniConfigCodes.MesesMinimo, 1m),
            LeadTimeDefaultDias: Dec(PlaniConfigCodes.LeadTimeDefaultDias, 30m),
            FactorStockMaxA: Dec(PlaniConfigCodes.FactorStockMaxA, 0.75m),
            FactorStockMaxB: Dec(PlaniConfigCodes.FactorStockMaxB, 1.00m),
            FactorStockMaxC: Dec(PlaniConfigCodes.FactorStockMaxC, 1.50m),
            AbcCorteA: Dec(PlaniConfigCodes.AbcCorteA, 80m),
            AbcCorteB: Dec(PlaniConfigCodes.AbcCorteB, 95m),
            NivelServicio: Dec(PlaniConfigCodes.NivelServicio, 0.95m),
            Z90: Dec(PlaniConfigCodes.Z90, 1.2816m),
            Z95: Dec(PlaniConfigCodes.Z95, 1.6449m),
            Z975: Dec(PlaniConfigCodes.Z975, 1.96m),
            Z99: Dec(PlaniConfigCodes.Z99, 2.3263m),
            FamiliasExcluidas: excluidas.ToList());
    }
}

/// <summary>
/// Opción de fórmula activa por concepto (A, B, C...). Reemplaza a pln_fn_get_opcion_activa:
/// la opción activa del concepto; si no hay ninguna activa, la primera; si no existe el concepto, 'A'.
/// </summary>
public sealed record PlaniOpciones(char ConsumoPromedio, char LeadTime, char PuntoPedido, char StockMaximo)
{
    public const string ConceptoConsumoPromedio = "CP";
    public const string ConceptoLeadTime = "LT";
    public const string ConceptoPuntoPedido = "PP";
    public const string ConceptoStockMaximo = "SM";

    public static async Task<PlaniOpciones> CargarAsync(IUnitOfWork uow, CancellationToken ct)
    {
        var opciones = await uow.Logistica.Transacciones.PlaniFormulaOpciones.Query().AsNoTracking()
            .Select(o => new { o.ConceptoCode, o.Code, o.IsActive })
            .ToListAsync(ct);

        char Activa(string concepto)
        {
            var delConcepto = opciones.Where(o => o.ConceptoCode == concepto).OrderBy(o => o.Code, StringComparer.Ordinal).ToList();
            var elegida = delConcepto.FirstOrDefault(o => o.IsActive) ?? delConcepto.FirstOrDefault();
            return elegida is null || string.IsNullOrEmpty(elegida.Code) ? 'A' : char.ToUpperInvariant(elegida.Code[0]);
        }

        return new PlaniOpciones(
            Activa(ConceptoConsumoPromedio),
            Activa(ConceptoLeadTime),
            Activa(ConceptoPuntoPedido),
            Activa(ConceptoStockMaximo));
    }
}
