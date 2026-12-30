namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Calculo
{
    public sealed record TramoQuinta(decimal DesdeUit, decimal? HastaUit, decimal Tasa);

    /// <summary>Datos acumulados del año de una persona, anteriores al mes que se calcula.</summary>
    /// <param name="AfectoAnterior">Remuneración afecta de los meses anteriores.</param>
    /// <param name="Retenido">Retenciones hasta el mes de corte (<see cref="QuintaCalculator.MesCorte"/>).</param>
    public sealed record AcumuladoQuinta(decimal AfectoAnterior, decimal Retenido);

    /// <summary>
    /// Retención mensual de renta de quinta categoría con el método de la planilla mensual del legacy
    /// (pl_sp_calcula_5ta_categoria): se proyecta el ingreso fijo por los meses que faltan más las
    /// gratificaciones pendientes, se suma lo ya percibido, se restan 7 UIT, se aplican los tramos y lo que
    /// falta retener se divide según el mes.
    /// </summary>
    public static class QuintaCalculator
    {
        public const int UitInafectas = 7;

        /// <summary>Hasta qué mes se descuentan las retenciones ya hechas.</summary>
        public static int MesCorte(int mes) => mes switch
        {
            <= 3 => 0,
            4 => 3,
            <= 7 => 4,
            8 => 7,
            <= 11 => 8,
            _ => 11
        };

        private static int Divisor(int mes) => mes switch
        {
            <= 3 => 12,
            4 => 9,
            <= 7 => 8,
            8 => 5,
            <= 11 => 4,
            _ => 1
        };

        /// <summary>Sueldos que faltan, contando el mes en curso y las gratificaciones de julio y diciembre.</summary>
        private static int SueldosPendientes(int mes) => 13 - mes + (mes <= 6 ? 2 : mes <= 11 ? 1 : 0);

        public static decimal Retencion(
            int mes, decimal fijoDelMes, decimal variableDelMes, AcumuladoQuinta acumulado,
            decimal uit, IReadOnlyList<TramoQuinta> tramos)
        {
            var renta = fijoDelMes * SueldosPendientes(mes) + variableDelMes + acumulado.AfectoAnterior
                        - UitInafectas * uit;
            if (renta <= 0) return 0;

            decimal impuesto = 0;
            foreach (var t in tramos)
            {
                var desde = t.DesdeUit * uit;
                var hasta = t.HastaUit is { } h ? h * uit : decimal.MaxValue;
                if (renta > desde) impuesto += (Math.Min(renta, hasta) - desde) * t.Tasa / 100;
            }

            impuesto = Math.Round(impuesto, 2, MidpointRounding.AwayFromZero);
            var cuota = Math.Round((impuesto - acumulado.Retenido) / Divisor(mes), 2, MidpointRounding.AwayFromZero);
            return Math.Max(0, cuota);
        }
    }
}
