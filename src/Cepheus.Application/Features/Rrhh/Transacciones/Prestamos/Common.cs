namespace Cepheus.Application.Features.Rrhh.Transacciones.Prestamos
{
    internal static class PrestamoRules
    {
        // Orígenes que la planilla descuenta (legacy: ttablas 030) y la variable que alimenta cada uno.
        public const string OrigenEmpresa = "001", OrigenScotiabank = "003";

        public static readonly IReadOnlyDictionary<string, string> Origenes = new Dictionary<string, string>
        {
            ["001"] = "Firth",
            ["002"] = "Banco Interbank",
            ["003"] = "Scotiabank",
            ["004"] = "Teléfono",
        };

        public static readonly IReadOnlyDictionary<string, string> Tipos = new Dictionary<string, string>
        {
            ["001"] = "Efectivo",
            ["002"] = "Celular",
            ["003"] = "Materiales",
        };

        public static readonly IReadOnlyDictionary<string, string> VariablePorOrigen = new Dictionary<string, string>
        {
            [OrigenEmpresa] = "PRS",
            [OrigenScotiabank] = "PR1",
        };
    }
}
