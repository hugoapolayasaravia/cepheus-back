using System.Globalization;
using ClosedXML.Excel;

namespace Cepheus.API.Endpoints.Facturacion.Transacciones;

/// <summary>
/// Lee la plantilla de Excel de la hoja de corte del sistema anterior (w_ges_reg_hoja_corte, ue_importa_hc), en las
/// mismas celdas: bovedillas en las filas 20 a 26 (serie en la columna E, cantidad en la N) y viguetas desde la fila 44
/// en la zona de la columna CO (paño, serie, longitud, unidad, cantidad, cables lado 1, cables lado 2) hasta el
/// primer paño vacío. Solo lee: no valida productos ni graba.
/// </summary>
public static class HojaCorteExcelReader
{
    public sealed record Fila(int Origen, string? Panel, string Producto, decimal? Longitud, decimal? Cantidad, decimal? Cables1, decimal? Cables2);

    public sealed record Resultado(List<Fila> Viguetas, List<Fila> Bovedillas);

    private const int ColSerieBovedilla = 5;     // E
    private const int ColCantidadBovedilla = 14; // N
    private const int ColPano = 93;              // CO

    public static Resultado Leer(Stream stream)
    {
        using var libro = new XLWorkbook(stream);
        var hoja = libro.Worksheets.First();

        var bovedillas = new List<Fila>();

        for (var f = 20; f <= 26; f++)
        {
            var producto = Texto(hoja.Cell(f, ColSerieBovedilla));
            var cantidad = Numero(hoja.Cell(f, ColCantidadBovedilla));

            if (producto.Length > 0 && (cantidad ?? 0m) > 0m)
            {
                bovedillas.Add(new Fila(f, null, producto, null, cantidad, null, null));
            }
        }

        var viguetas = new List<Fila>();

        for (var f = 44; f <= 2000; f++)
        {
            var pano = Texto(hoja.Cell(f, ColPano));

            if (pano.Length == 0)
            {
                break;
            }

            viguetas.Add(new Fila(
                f,
                pano,
                Texto(hoja.Cell(f, ColPano + 1)),
                Numero(hoja.Cell(f, ColPano + 2)),
                Numero(hoja.Cell(f, ColPano + 4)),
                Numero(hoja.Cell(f, ColPano + 5)),
                Numero(hoja.Cell(f, ColPano + 6))));
        }

        return new Resultado(viguetas, bovedillas);
    }

    private static string Texto(IXLCell celda)
        => celda.IsEmpty() ? string.Empty : celda.GetString().Trim();

    private static decimal? Numero(IXLCell celda)
    {
        if (celda.IsEmpty())
        {
            return null;
        }

        if (celda.DataType == XLDataType.Number)
        {
            return (decimal)celda.GetDouble();
        }

        return decimal.TryParse(
            celda.GetString().Trim().Replace(',', '.'),
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var d)
            ? d
            : null;
    }
}
