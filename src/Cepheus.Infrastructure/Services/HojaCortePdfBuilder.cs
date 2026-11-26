using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.Common;
using Cepheus.Domain.Facturacion.Enum;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace Cepheus.Infrastructure.Services
{
    /// <summary>PDF de la hoja de corte (A4 vertical): cabecera, viguetas por producto, bovedillas y consolidado de viguetas.</summary>
    public class HojaCortePdfBuilder : IHojaCortePdfBuilder
    {
        private readonly IReportSettings _reportSettings;

        public HojaCortePdfBuilder(IReportSettings reportSettings) => _reportSettings = reportSettings;

        static HojaCortePdfBuilder()
        {
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
        }

        private static string N2(decimal? v) => v is null ? string.Empty : v.Value.ToString("N2", System.Globalization.CultureInfo.InvariantCulture);
        private static string Q(decimal v) => v == decimal.Truncate(v) ? v.ToString("N0", System.Globalization.CultureInfo.InvariantCulture) : N2(v);
        private static string F(DateTime? v) => v?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty;

        private static string EstadoAbrev(EstadoHojaCorte e) => e switch
        {
            EstadoHojaCorte.Pendiente => "PR",
            EstadoHojaCorte.Anulado => "AN",
            _ => "CE",
        };

        public byte[] Build(HojaCorteResponse h)
        {
            var es = new System.Globalization.CultureInfo("es-PE");
            var doc = new Document();
            doc.Info.Title = $"Hoja de corte {h.Year}-{h.Code}";
            var normal = doc.Styles[StyleNames.Normal]!;
            normal.Font.Name = "Arial";
            normal.Font.Size = 8;

            var sec = doc.AddSection();
            sec.PageSetup.PageFormat = PageFormat.A4;
            sec.PageSetup.Orientation = Orientation.Portrait;
            sec.PageSetup.LeftMargin = Unit.FromCentimeter(1.5);
            sec.PageSetup.RightMargin = Unit.FromCentimeter(1.5);
            sec.PageSetup.TopMargin = Unit.FromCentimeter(1.5);
            sec.PageSetup.BottomMargin = Unit.FromCentimeter(1.5);

            // ---- Título ----
            var tt = sec.AddTable();
            tt.Borders.Width = 0.5;
            tt.TopPadding = 6;
            tt.BottomPadding = 6;
            tt.AddColumn(Unit.FromCentimeter(4.5));
            tt.AddColumn(Unit.FromCentimeter(9.0));
            tt.AddColumn(Unit.FromCentimeter(4.5));
            var ft = tt.AddRow();
            ft.Cells[0].AddParagraph($"[{_reportSettings.CompanyName}]");
            var pt = ft.Cells[1].AddParagraph("REPORTE HOJAS DE CORTE");
            pt.Format.Font.Bold = true;
            pt.Format.Font.Size = 10;
            pt.Format.Alignment = ParagraphAlignment.Center;
            var pp = ft.Cells[2].AddParagraph();
            pp.Format.Alignment = ParagraphAlignment.Right;
            pp.AddText("Página : ");
            pp.AddPageField();
            pp.AddText(" de ");
            pp.AddNumPagesField();
            sec.AddParagraph().Format.SpaceAfter = Unit.FromCentimeter(0.1);

            // ---- Cabecera en dos columnas ----
            var cab = sec.AddTable();
            cab.Borders.Width = 0.5;
            cab.LeftPadding = 4;
            cab.RightPadding = 4;
            cab.TopPadding = 3;
            cab.BottomPadding = 3;
            cab.AddColumn(Unit.FromCentimeter(10.0));
            cab.AddColumn(Unit.FromCentimeter(8.0));
            var fila = cab.AddRow();
            var izq = new (string, string?, bool)[]
            {
                ("H.C.:", $"{h.Year}  {h.Code}", true),
                ("Fecha:", h.Date.ToString("dddd dd 'de' MMMM 'de' yyyy", es), false),
                ("Sector:", h.Sector, false),
                ("Cliente:", $"{h.ClienteCode} {h.ClientName}", false),
                ("Obra:", $"{h.ObraCode}   {h.WorkName}", false),
                ("Dirección:", h.WorkAddress, false),
                ("Vendedor:", $"{h.VendedorCode}   {h.VendedorName}", false),
                ("Despachador:", string.Empty, false),
                ("Preparado por:", string.Empty, false),
                ("Observación:", h.Observations, false),
            };
            var der = new (string, string?, bool)[]
            {
                ("Tipo:", h.TipoHojaCorteName, true),
                ("Estado:", EstadoAbrev(h.Status), true),
                ("Hora:", h.Date.ToString("HH:mm"), false),
                ("Piso:", h.Floor, false),
                ("Turno:", h.Turn.ToString().ToUpperInvariant(), false),
                ("Fecha Almacenaje:", F(h.StorageDate), false),
                ("Técnico:", $"{h.TecnicoCode} {h.TecnicoName}", false),
                ("Fecha Despacho Vig:", F(h.ClientViguetaDispatchDate), false),
                ("Bov:", F(h.ClientBovedillaDispatchDate), false),
                ("Jefe Turno:", "______________________", false),
                ("Revisado:", "______________________", false),
                ("Despachado:", "______________________", false),
            };
            foreach (var (celda, datos) in new[] { (fila.Cells[0], izq), (fila.Cells[1], der) })
            {
                foreach (var (etiqueta, valor, negrita) in datos)
                {
                    var p = celda.AddParagraph();
                    p.AddFormattedText(etiqueta + " ", TextFormat.NotBold);
                    p.AddFormattedText(valor ?? string.Empty, negrita ? TextFormat.Bold : TextFormat.NotBold);
                }
            }

            // ---- Viguetas (16) y bovedillas (18) en la misma grilla ----
            if (h.Viguetas.Count > 0 || h.Bovedillas.Count > 0)
            {
                sec.AddParagraph().Format.SpaceAfter = Unit.FromCentimeter(0.2);
                var t = NuevaTabla(sec, 1.0, 5.2, 1.3, 1.2, 1.3, 1.3, 1.1, 1.7, 1.6, 1.1, 1.1, 1.1);
                Encabezado(t, "Paño", "Serie / Producto", "Long.", "Cant", "Cable L1", "Cable L2", "Lados", "Total", "Cant. x Lados", "Lote 1", "Lote 2", "Lote 3");

                void Grupo(string texto)
                {
                    var r = t.AddRow();
                    r.Format.Font.Bold = true;
                    r.Format.Font.Italic = true;
                    r.Borders.Width = 0;
                    r.Cells[0].MergeRight = 11;
                    r.Cells[0].AddParagraph(texto);
                }

                if (h.Viguetas.Count > 0)
                {
                    Grupo("16   VIGUETAS");
                    foreach (var v in h.Viguetas.OrderByDescending(x => x.ProductoCode, StringComparer.Ordinal).ThenByDescending(x => x.Length ?? 0).ThenByDescending(x => x.Quantity))
                    {
                        var f = t.AddRow();
                        var vals = new[]
                        {
                            v.Panel ?? string.Empty, $"{v.ProductoCode}  {v.ProductoName}", N2(v.Length), Q(v.Quantity),
                            (v.CablesSide1 ?? 0) > 0 ? Q(v.CablesSide1!.Value) : string.Empty, (v.CablesSide2 ?? 0) > 0 ? Q(v.CablesSide2!.Value) : string.Empty,
                            v.Sides == 0 ? string.Empty : v.Sides.ToString(), N2(v.TotalLength), v.Sides == 0 ? string.Empty : Q(v.Quantity * v.Sides),
                            v.Lot1 ?? string.Empty, v.Lot2 ?? string.Empty, v.Lot3 ?? string.Empty,
                        };
                        for (var c = 0; c < vals.Length; c++)
                        {
                            var p = f.Cells[c].AddParagraph(vals[c]);
                            if (c is >= 2 and <= 8 && c != 6) p.Format.Alignment = ParagraphAlignment.Right;
                        }
                    }
                }

                if (h.Bovedillas.Count > 0)
                {
                    Grupo("18   BOVEDILLA");
                    foreach (var b in h.Bovedillas.OrderByDescending(x => x.ProductoCode, StringComparer.Ordinal).ThenByDescending(x => x.Quantity))
                    {
                        // Sin longitud el total es la cantidad (isnull(longitud,1) del reporte del sistema anterior). Sin lotes.
                        var f = t.AddRow();
                        f.Cells[1].AddParagraph($"{b.ProductoCode}  {b.ProductoName}");
                        f.Cells[3].AddParagraph(Q(b.Quantity)).Format.Alignment = ParagraphAlignment.Right;
                        f.Cells[7].AddParagraph(N2(b.Quantity)).Format.Alignment = ParagraphAlignment.Right;
                    }
                }
            }

            // ---- Consolidado de viguetas ----
            if (h.Viguetas.Count > 0)
            {
                Titulo(sec, "CONSOLIDADO DE VIGUETAS");
                var t = NuevaTabla(sec, 10.0, 3.5, 4.5);
                Encabezado(t, "Producto", "Cantidad", "Total");
                foreach (var g in h.Viguetas.GroupBy(v => v.ProductoCode).OrderBy(g => g.Key))
                {
                    var f = t.AddRow();
                    f.Cells[0].AddParagraph($"{g.Key}  {g.First().ProductoName}");
                    f.Cells[1].AddParagraph(Q(g.Sum(x => x.Quantity))).Format.Alignment = ParagraphAlignment.Right;
                    f.Cells[2].AddParagraph(N2(g.Sum(x => x.TotalLength))).Format.Alignment = ParagraphAlignment.Right;
                }

                var tot = t.AddRow();
                tot.Format.Font.Bold = true;
                tot.Cells[0].AddParagraph("Total Vigueta          Total M.l.");
                tot.Cells[1].AddParagraph(Q(h.Viguetas.Sum(x => x.Quantity))).Format.Alignment = ParagraphAlignment.Right;
                tot.Cells[2].AddParagraph(N2(h.Viguetas.Sum(x => x.TotalLength))).Format.Alignment = ParagraphAlignment.Right;
            }

            var renderer = new PdfDocumentRenderer { Document = doc };
            renderer.RenderDocument();
            using var stream = new MemoryStream();
            renderer.PdfDocument.Save(stream, false);
            return stream.ToArray();
        }

        private static void Titulo(Section sec, string texto)
        {
            var p = sec.AddParagraph(texto);
            p.Format.Font.Bold = true;
            p.Format.Font.Color = Color.FromRgb(142, 27, 58);
            p.Format.SpaceBefore = Unit.FromCentimeter(0.4);
            p.Format.SpaceAfter = Unit.FromCentimeter(0.15);
        }

        private static Table NuevaTabla(Section sec, params double[] anchosCm)
        {
            var t = sec.AddTable();
            t.Borders.Width = 0.25;
            t.Borders.Color = Colors.Gray;
            t.LeftPadding = 2;
            t.RightPadding = 2;
            t.TopPadding = 1;
            t.BottomPadding = 1;
            foreach (var a in anchosCm) t.AddColumn(Unit.FromCentimeter(a));
            return t;
        }

        private static void Encabezado(Table t, params string[] titulos)
        {
            var r = t.AddRow();
            r.HeadingFormat = true;
            r.Format.Font.Bold = true;
            r.Shading.Color = Color.FromRgb(232, 237, 245);
            for (var c = 0; c < titulos.Length; c++) r.Cells[c].AddParagraph(titulos[c]);
        }
    }
}
