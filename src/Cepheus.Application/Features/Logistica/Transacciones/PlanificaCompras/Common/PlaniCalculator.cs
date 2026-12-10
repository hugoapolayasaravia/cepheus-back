using System.Globalization;
using Cepheus.Domain.Logistica.Enum;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;

/// <summary>Datos de un artículo ya resueltos, listos para calcular (sin acceso a base de datos).</summary>
public sealed record PlaniArticuloEntrada(
    MetodoPlanificacion? Metodo,
    AbcClass? Abc,
    decimal? LeadTimePactado,
    decimal? LeadTimeReal,
    decimal Consumo3Meses,
    decimal Consumo12Meses,
    decimal DesviacionConsumoMensual,
    decimal? DesviacionLeadTime,
    decimal StockMinimoBase,
    decimal StockMaximoBase,
    decimal StockSeguridad,
    decimal StockActual,
    decimal StockTransito,
    decimal Precio,
    bool PermiteDecimales,
    decimal LoteCompra = 0m,
    decimal MultiploCompra = 0m);

public sealed record PlaniArticuloResultado(
    decimal ConsumoPromedioUsado,
    decimal ConsumoDiario,
    decimal LeadTimeUsado,
    decimal StockSeguridad,
    decimal PuntoPedido,
    decimal StockMinimo,
    decimal StockMaximo,
    decimal StockPrevisto,
    decimal CantidadSugerida,
    decimal ValorSugerido,
    string Motivo,
    bool Disparo);

/// <summary>
/// Fórmulas de la planificación de compras, portadas de los SP pln_sp_calcula_demanda, pln_sp_calcula_lead_time,
/// pln_sp_calcula_punto_pedido y pln_sp_genera_sugerencia. Son funciones puras: sin base de datos ni reloj,
/// por eso se pueden probar con tests unitarios.
/// </summary>
public static class PlaniCalculator
{
    // ---------------------------------------------------------------- consumo

    /// <summary>
    /// Los últimos <paramref name="cantidad"/> meses que terminan en el mes de la fecha de cierre (ese incluido),
    /// como AAAAMM. Con cierre al 30-abr y 3 meses: 202604, 202603, 202602.
    /// </summary>
    public static IReadOnlyList<string> UltimosPeriodos(DateTime fechaCierre, int cantidad)
    {
        var cierre = fechaCierre.Date;
        return Enumerable.Range(0, cantidad).Select(k => PlaniRules.PeriodOf(cierre.AddMonths(-k))).ToList();
    }

    /// <summary>
    /// Promedios mensuales de consumo, con las ventanas de sp_sic_cpm (versión 1): los 3 y los 12 meses más recientes,
    /// el mes de cierre incluido. (pln_sp_calcula_demanda, versión 2, dejaba fuera el último mes en la ventana de 3.)
    /// </summary>
    public static (decimal Promedio3, decimal Promedio12) PromediosConsumo(
        IReadOnlyDictionary<string, decimal> consumoPorPeriodo, DateTime fechaCierre)
    {
        var suma3 = UltimosPeriodos(fechaCierre, 3).Sum(p => consumoPorPeriodo.GetValueOrDefault(p));
        var suma12 = UltimosPeriodos(fechaCierre, 12).Sum(p => consumoPorPeriodo.GetValueOrDefault(p));
        return (suma3 / 3m, suma12 / 12m);
    }

    /// <summary>Desviación estándar muestral del consumo mensual de los últimos 12 meses (los meses sin consumo cuentan como 0).</summary>
    public static decimal DesviacionMensual(IReadOnlyDictionary<string, decimal> consumoPorPeriodo, DateTime fechaCierre)
    {
        var meses = UltimosPeriodos(fechaCierre, 12).Select(p => consumoPorPeriodo.GetValueOrDefault(p)).ToList();
        return DesviacionMuestral(meses);
    }

    /// <summary>Desviación estándar muestral de los días de lead time (solo valores &gt; 0). Null con menos de 2 datos.</summary>
    public static decimal? DesviacionLeadTime(IReadOnlyCollection<int> dias)
    {
        var validos = dias.Where(d => d > 0).Select(d => (decimal)d).ToList();
        return validos.Count < 2 ? null : DesviacionMuestral(validos);
    }

    private static decimal DesviacionMuestral(IReadOnlyCollection<decimal> valores)
    {
        if (valores.Count < 2)
            return 0m;

        var media = valores.Average();
        var sumaCuadrados = valores.Sum(v => (v - media) * (v - media));
        return Raiz(sumaCuadrados / (valores.Count - 1));
    }

    private static decimal Raiz(decimal valor) => valor <= 0m ? 0m : (decimal)Math.Sqrt((double)valor);

    // ---------------------------------------------------------------- ABC

    /// <summary>
    /// Clasificación ABC de Logi_sp_Rpt_ABC_SIC (versión 1): se ordena por valor consumido en 12 meses (cantidad x precio
    /// promedio), de mayor a menor, y se acumula el porcentaje de cada artículo sobre el total:
    /// menor que <paramref name="corteA"/> = A, menor que <paramref name="corteB"/> = B, el resto = C.
    /// Los artículos sin valor quedan en C. Si no hay consumo valorizado no clasifica a nadie.
    /// </summary>
    public static Dictionary<string, AbcClass> ClasificarAbc(
        IReadOnlyDictionary<string, decimal> valorPorArticulo, decimal corteA, decimal corteB)
    {
        var resultado = new Dictionary<string, AbcClass>(StringComparer.Ordinal);
        var total = valorPorArticulo.Values.Sum();
        if (total <= 0m)
            return resultado;

        var acumulado = 0m;
        foreach (var (articulo, valor) in valorPorArticulo
                     .OrderByDescending(x => x.Value)
                     .ThenBy(x => x.Key, StringComparer.Ordinal))
        {
            acumulado += Math.Round(valor / total * 100m, 6);
            resultado[articulo] = acumulado < corteA ? AbcClass.A
                : acumulado < corteB ? AbcClass.B
                : AbcClass.C;
        }

        return resultado;
    }

    /// <summary>Concepto CP. A = el mayor de 3 y 12 meses (también por defecto), B = 12 meses, C = 3 meses.</summary>
    public static decimal ConsumoUsado(char opcion, decimal promedio3, decimal promedio12) => opcion switch
    {
        'B' => promedio12,
        'C' => promedio3,
        _ => Math.Max(promedio3, promedio12)
    };

    // ---------------------------------------------------------------- lead time

    /// <summary>
    /// Lead time real de un artículo a partir de los días de sus últimas compras (solo valores &gt; 0).
    /// Con 4 compras o menos es el promedio simple; con más se aplica la política de valores extremos
    /// (A descarta el máximo, B el mínimo, C ambos, D ninguno). Devuelve null si no hay datos o si
    /// la depuración deja la lista vacía (como el AVG sobre cero filas del legacy).
    /// </summary>
    public static decimal? LeadTimeReal(IReadOnlyCollection<int> dias, PoliticaOutlier politica)
    {
        var validos = dias.Where(d => d > 0).ToList();
        if (validos.Count == 0)
            return null;

        decimal? Promedio(IEnumerable<int> valores)
        {
            var lista = valores.ToList();
            return lista.Count == 0 ? null : (decimal)lista.Sum(x => (long)x) / lista.Count;
        }

        if (validos.Count <= 4)
            return Promedio(validos);

        var min = validos.Min();
        var max = validos.Max();

        return politica switch
        {
            PoliticaOutlier.A => Promedio(validos.Where(d => d < max)),
            PoliticaOutlier.B => Promedio(validos.Where(d => d > min)),
            PoliticaOutlier.C => Promedio(validos.Where(d => d < max && d > min)),
            _ => Promedio(validos)
        };
    }

    /// <summary>
    /// Concepto LT. A (por defecto) = real si existe, si no el pactado; B = pactado; C = el mayor entre real y pactado.
    /// Si el pactado es 0 o no existe se usa el lead time por defecto (legacy: 30 días).
    /// </summary>
    public static decimal LeadTimeUsado(char opcion, decimal? real, decimal? pactado, decimal porDefecto)
    {
        var respaldo = pactado is > 0 ? pactado.Value : porDefecto;
        var r = real ?? 0m;

        return opcion switch
        {
            'B' => respaldo,
            'C' => r > (pactado ?? 0m) ? r : respaldo,
            _ => r > 0 ? r : respaldo
        };
    }

    // ---------------------------------------------------------------- stock de seguridad (SIC)

    /// <summary>Valor Z del nivel de servicio: el de la tabla (90 %, 95 %, 97,5 %, 99 %) más cercano a <c>NIVEL_SERVICIO</c>.</summary>
    public static decimal ZPorNivelServicio(PlaniParametros p)
    {
        var tabla = new (decimal Nivel, decimal Z)[]
        {
            (0.90m, p.Z90), (0.95m, p.Z95), (0.975m, p.Z975), (0.99m, p.Z99)
        };

        return tabla.OrderBy(x => Math.Abs(x.Nivel - p.NivelServicio)).First().Z;
    }

    /// <summary>
    /// Stock de seguridad estadístico: Z x raíz(LT x sigma_d^2 + d^2 x sigma_LT^2), con LT en días, d el consumo diario
    /// y sigma_d^2 la varianza diaria (la mensual entre los días del mes). Sin desviación del lead time queda
    /// Z x sigma_d x raiz(LT), la versión simplificada del documento funcional.
    /// </summary>
    public static decimal StockSeguridadSic(
        decimal z, decimal leadTime, decimal desviacionMensual, decimal consumoDiario, decimal? desviacionLeadTime, decimal diasMes)
    {
        var varianzaDiaria = desviacionMensual * desviacionMensual / diasMes;
        var termino = leadTime * varianzaDiaria;

        if (desviacionLeadTime is > 0m)
            termino += consumoDiario * consumoDiario * desviacionLeadTime.Value * desviacionLeadTime.Value;

        return z * Raiz(termino);
    }

    // ---------------------------------------------------------------- stocks

    /// <summary>Concepto PP. A (por defecto) = consumo diario x LT x (1 + colchón%), B = consumo diario x LT + stock de seguridad, C = consumo diario x LT.</summary>
    public static decimal PuntoPedido(char opcion, decimal consumoDiario, decimal leadTime, decimal factorColchon, decimal stockSeguridad)
    {
        var demandaEnLeadTime = consumoDiario * leadTime;

        return opcion switch
        {
            'B' => demandaEnLeadTime + stockSeguridad,
            'C' => demandaEnLeadTime,
            _ => demandaEnLeadTime * (1m + factorColchon / 100m)
        };
    }

    /// <summary>Concepto SM. A (por defecto) = consumo x factor ABC, B = consumo x meses de cobertura, C = el máximo definido en el artículo.</summary>
    public static decimal StockMaximo(char opcion, decimal consumoUsado, AbcClass? abc, decimal maximoDelArticulo, PlaniParametros p) => opcion switch
    {
        'B' => consumoUsado * p.MesesCobertura,
        'C' => maximoDelArticulo,
        _ => consumoUsado * p.FactorStockMax(abc)
    };

    /// <summary>
    /// Stock mínimo. Es el que fijó el planificador en StockArticulos para todos los métodos; solo en STM, si el artículo
    /// no tiene mínimo definido (0), se usa consumo x meses de stock mínimo como respaldo.
    /// </summary>
    public static decimal StockMinimo(MetodoPlanificacion? metodo, decimal consumoUsado, decimal minimoDelArticulo, decimal mesesMinimo) =>
        metodo == MetodoPlanificacion.STM && minimoDelArticulo <= 0m ? consumoUsado * mesesMinimo : minimoDelArticulo;

    /// <summary>Unidades sin decimales se redondean hacia arriba; con decimales, a 2 (como CEILING / ROUND de SQL Server).</summary>
    public static decimal Redondear(decimal valor, bool permiteDecimales) =>
        permiteDecimales
            ? Math.Round(valor, 2, MidpointRounding.AwayFromZero)
            : Math.Ceiling(valor);

    // ---------------------------------------------------------------- sugerencia

    /// <summary>
    /// ¿Se dispara la compra? Según el método del artículo:
    ///   STM = regla binaria, solo el stock mínimo (previsto &lt;= mínimo);
    ///   CPM y SIC = solo el punto de pedido (previsto &lt;= PP);
    ///   sin método = cualquiera de los dos (como el legacy).
    /// El stock previsto es stock actual + en tránsito.
    /// </summary>
    public static bool Dispara(MetodoPlanificacion? metodo, decimal consumoUsado, decimal previsto, decimal puntoPedido, decimal minimo)
    {
        switch (metodo)
        {
            case MetodoPlanificacion.STM:
                // Sin mínimo definido ni stock no hay nada que reponer.
                return minimo > 0m && previsto <= minimo;
            case MetodoPlanificacion.CPM:
            case MetodoPlanificacion.SIC:
                return !(consumoUsado == 0m && previsto == 0m) && previsto <= puntoPedido;
            default:
                return !(consumoUsado == 0m && previsto == 0m) && (previsto <= puntoPedido || previsto <= minimo);
        }
    }

    /// <summary>
    /// Cantidad a comprar (sin redondear a unidades). Solo si <see cref="Dispara"/>.
    ///   STM: repone hasta mínimo + lote de compra; sin lote, hasta el máximo; sin máximo, un mes de consumo (o 1 unidad).
    ///   CPM y SIC (y sin método): repone hasta el máximo; sin máximo útil, un mes de consumo; como último recurso 1 unidad.
    /// Después se respeta el lote mínimo de compra (si lo hay) y se sube al siguiente múltiplo de compra.
    /// </summary>
    public static decimal CantidadSugerida(
        MetodoPlanificacion? metodo, decimal consumoUsado, decimal previsto, decimal puntoPedido,
        decimal minimo, decimal maximo, decimal lote, decimal multiplo)
    {
        if (!Dispara(metodo, consumoUsado, previsto, puntoPedido, minimo))
            return 0m;

        decimal objetivo;
        if (metodo == MetodoPlanificacion.STM && lote > 0m)
            objetivo = minimo + lote;
        else
            objetivo = maximo;

        decimal cantidad;
        if (objetivo > previsto) cantidad = objetivo - previsto;
        else if (consumoUsado > 0m) cantidad = consumoUsado;
        else cantidad = 1m;

        if (lote > 0m && cantidad < lote) cantidad = lote;
        if (multiplo > 0m) cantidad = Math.Ceiling(cantidad / multiplo) * multiplo;

        return cantidad;
    }

    public static string Motivo(
        MetodoPlanificacion? metodo, decimal consumoUsado, decimal previsto, decimal puntoPedido, decimal minimo)
    {
        if (metodo == MetodoPlanificacion.STM)
        {
            if (minimo <= 0m)
                return "Sin stock mínimo definido (ignorado)";

            return previsto <= minimo
                ? $"Dispara por mínimo: stock {Fmt(previsto)} <= Min {Fmt(minimo)}"
                : $"Stock suficiente: stock {Fmt(previsto)} > Min {Fmt(minimo)}";
        }

        if (consumoUsado == 0m && previsto == 0m)
            return "Sin consumo ni stock (ignorado)";

        if (previsto <= puntoPedido)
            return $"Dispara por consumo: stock {Fmt(previsto)} <= PP {Fmt(puntoPedido)}";

        if (metodo is null && previsto <= minimo)
            return $"Dispara por mínimo: stock {Fmt(previsto)} <= Min {Fmt(minimo)}";

        return $"Stock suficiente: stock {Fmt(previsto)} > PP {Fmt(puntoPedido)}";
    }

    private static string Fmt(decimal valor) => valor.ToString("0.##", CultureInfo.InvariantCulture);

    // ---------------------------------------------------------------- artículo completo

    public static PlaniArticuloResultado Calcular(
        PlaniArticuloEntrada e, PlaniOpciones opciones, PlaniParametros p, decimal factorColchon)
    {
        var consumoUsado = ConsumoUsado(opciones.ConsumoPromedio, e.Consumo3Meses, e.Consumo12Meses);
        var consumoDiario = consumoUsado / p.DiasMes;

        var leadTime = LeadTimeUsado(opciones.LeadTime, e.LeadTimeReal, e.LeadTimePactado, p.LeadTimeDefaultDias);

        // Stock de seguridad y punto de pedido:
        //   SIC: estadístico, PP = demanda en el lead time + SS.
        //   CPM / STM: si el planificador definió un stock de seguridad fijo en el artículo, PP = demanda + ese SS;
        //   si no, se usa el colchón % (fórmula PP activa) y el SS informado es ese colchón.
        var esSic = e.Metodo == MetodoPlanificacion.SIC;
        var demandaLeadTime = consumoDiario * leadTime;
        char opcionPp;
        decimal stockSeguridad;
        if (esSic)
        {
            stockSeguridad = StockSeguridadSic(ZPorNivelServicio(p), leadTime, e.DesviacionConsumoMensual, consumoDiario, e.DesviacionLeadTime, p.DiasMes);
            opcionPp = 'B';
        }
        else if (e.StockSeguridad > 0m)
        {
            stockSeguridad = e.StockSeguridad;
            opcionPp = 'B';
        }
        else
        {
            opcionPp = opciones.PuntoPedido;
            stockSeguridad = opcionPp is not 'B' and not 'C' ? demandaLeadTime * factorColchon / 100m : 0m;
        }

        var puntoPedido = Redondear(
            PuntoPedido(opcionPp, consumoDiario, leadTime, factorColchon, stockSeguridad), e.PermiteDecimales);
        var maximo = Redondear(
            StockMaximo(opciones.StockMaximo, consumoUsado, e.Abc, e.StockMaximoBase, p), e.PermiteDecimales);
        var minimo = Redondear(
            StockMinimo(e.Metodo, consumoUsado, e.StockMinimoBase, p.MesesMinimo), e.PermiteDecimales);

        var previsto = e.StockActual + e.StockTransito;

        var sugerida = Redondear(
            CantidadSugerida(e.Metodo, consumoUsado, previsto, puntoPedido, minimo, maximo, e.LoteCompra, e.MultiploCompra),
            e.PermiteDecimales);

        return new PlaniArticuloResultado(
            ConsumoPromedioUsado: consumoUsado,
            ConsumoDiario: consumoDiario,
            LeadTimeUsado: leadTime,
            StockSeguridad: stockSeguridad,
            PuntoPedido: puntoPedido,
            StockMinimo: minimo,
            StockMaximo: maximo,
            StockPrevisto: previsto,
            CantidadSugerida: sugerida,
            ValorSugerido: sugerida * e.Precio,
            Motivo: Motivo(e.Metodo, consumoUsado, previsto, puntoPedido, minimo),
            Disparo: sugerida > 0m);
    }
}
