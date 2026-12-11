using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.Common;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace Cepheus.Infrastructure.Services
{
    /// <summary>PDF de la orden de compra (A4 vertical): cabecera, proveedor, condiciones, detalle, totales y firmas.</summary>
    public class OrdenCompraPdfBuilder : IOrdenCompraPdfBuilder
    {
        private readonly IReportSettings _reportSettings;

        public OrdenCompraPdfBuilder(IReportSettings reportSettings) => _reportSettings = reportSettings;

        static OrdenCompraPdfBuilder()
        {
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
        }

        private static readonly System.Globalization.CultureInfo Inv = System.Globalization.CultureInfo.InvariantCulture;
        private static string N2(decimal v) => v.ToString("N2", Inv);
        private static string Q(decimal v) => v == decimal.Truncate(v) ? v.ToString("N0", Inv) : v.ToString("N2", Inv);
        private static string P(decimal v) => v.ToString("N4", Inv);
        private static string F(DateTime? v) => v?.ToString("dd/MM/yyyy") ?? string.Empty;
        private static string FH(DateTime? v) => v?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty;

        private static string EstadoTexto(string e) => e switch
        {
            "EntregaParcial" => "Entrega parcial",
            _ => e,
        };

        public byte[] Build(OrdenCompraImpresion o)
        {
            var simbolo = o.MonedaCode == "USD" ? "US$" : "S/";
            var wine = new Color(142, 27, 58);

            var doc = new Document();
            doc.Info.Title = $"Orden de compra {o.Code}";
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
            tt.Borders.Bottom.Width = 1.5;
            tt.Borders.Bottom.Color = wine;
            tt.BottomPadding = 6;
            tt.AddColumn(Unit.FromCentimeter(5.5));
            tt.AddColumn(Unit.FromCentimeter(7.0));
            tt.AddColumn(Unit.FromCentimeter(5.5));
            var ft = tt.AddRow();
            var pe = ft.Cells[0].AddParagraph(_reportSettings.CompanyName);
            pe.Format.Font.Bold = true;
            pe.Format.Font.Size = 9;
            var pt = ft.Cells[1].AddParagraph("ORDEN DE COMPRA");
            pt.Format.Font.Bold = true;
            pt.Format.Font.Size = 14;
            pt.Format.Font.Color = wine;
            pt.Format.Alignment = ParagraphAlignment.Center;
            ft.Cells[1].AddParagraph(o.Planta).Format.Alignment = ParagraphAlignment.Center;
            var pn = ft.Cells[2].AddParagraph();
            pn.Format.Alignment = ParagraphAlignment.Right;
            pn.AddText("N.º ");
            var nb = pn.AddFormattedText(o.Code, TextFormat.Bold);
            nb.Size = 14;
            var pf = ft.Cells[2].AddParagraph($"Fecha: {FH(o.FechaProceso)}");
            pf.Format.Alignment = ParagraphAlignment.Right;
            var pes = ft.Cells[2].AddParagraph(EstadoTexto(o.Estado).ToUpperInvariant());
            pes.Format.Alignment = ParagraphAlignment.Right;
            pes.Format.Font.Bold = true;
            pes.Format.Font.Color = wine;
            sec.AddParagraph().Format.SpaceAfter = Unit.FromCentimeter(0.15);

            // ---- Proveedor ----
            var tp = sec.AddTable();
            tp.Borders.Width = 0.5;
            tp.Borders.Left.Width = 2;
            tp.Borders.Left.Color = wine;
            tp.LeftPadding = 6;
            tp.TopPadding = 3;
            tp.BottomPadding = 3;
            tp.AddColumn(Unit.FromCentimeter(18.0));
            var rp = tp.AddRow();
            rp.Cells[0].AddParagraph("Proveedor");
            var pnom = rp.Cells[0].AddParagraph(o.ProveedorNombre);
            pnom.Format.Font.Bold = true;
            pnom.Format.Font.Size = 10;
            rp.Cells[0].AddParagraph($"Cód. {o.ProveedorCode}" + (string.IsNullOrWhiteSpace(o.ProveedorDocumento) ? string.Empty : $" · RUC/DNI {o.ProveedorDocumento}"));
            sec.AddParagraph().Format.SpaceAfter = Unit.FromCentimeter(0.15);

            // ---- Condiciones en dos columnas ----
            var cab = sec.AddTable();
            cab.Borders.Width = 0.5;
            cab.LeftPadding = 4;
            cab.RightPadding = 4;
            cab.TopPadding = 3;
            cab.BottomPadding = 3;
            cab.AddColumn(Unit.FromCentimeter(9.0));
            cab.AddColumn(Unit.FromCentimeter(9.0));
            var fila = cab.AddRow();
            var izq = new (string, string?)[]
            {
                ("Tipo de orden:", o.TipoOrden),
                ("Tipo de documento:", o.TipoDocumento),
                ("Forma de pago:", o.FormaPago),
                ("Moneda:", o.MonedaCode == "USD" ? "Dólares (US$)" : "Soles (S/)"),
                ("Comprador:", o.Comprador),
            };
            var der = new (string, string?)[]
            {
                ("Fecha de entrega:", F(o.FechaEntrega)),
                ("Lugar de envío:", o.LugarEnvio),
                ("Trámite:", o.Tramite),
                ("Unidad de negocio:", o.UnidadNegocio),
                ("Nota de compra:", o.Nota),
            };
            foreach (var (celda, datos) in new[] { (fila.Cells[0], izq), (fila.Cells[1], der) })
            {
                foreach (var (etiqueta, valor) in datos)
                {
                    var p = celda.AddParagraph();
                    p.AddFormattedText(etiqueta + " ", TextFormat.Bold);
                    p.AddText(valor ?? string.Empty);
                }
            }

            // ---- Detalle ----
            sec.AddParagraph().Format.SpaceAfter = Unit.FromCentimeter(0.2);
            var t = sec.AddTable();
            t.Borders.Width = 0.25;
            t.LeftPadding = 3;
            t.RightPadding = 3;
            t.TopPadding = 2;
            t.BottomPadding = 2;
            var widths = new[] { 0.9, 2.0, 6.3, 1.0, 1.6, 1.9, 1.5, 1.8 };
            foreach (var w in widths) t.AddColumn(Unit.FromCentimeter(w));
            var heads = new[] { "Ítem", "Código", "Descripción", "Unid.", "Cantidad", "Precio", "Dscto.", "Total" };
            var hr = t.AddRow();
            hr.HeadingFormat = true;
            hr.Format.Font.Bold = true;
            hr.Format.Font.Color = Colors.White;
            hr.Shading.Color = wine;
            for (var c = 0; c < heads.Length; c++)
            {
                var p = hr.Cells[c].AddParagraph(heads[c]);
                if (c >= 4) p.Format.Alignment = ParagraphAlignment.Right;
                if (c is 0 or 3) p.Format.Alignment = ParagraphAlignment.Center;
            }

            foreach (var l in o.Lineas)
            {
                var r = t.AddRow();
                r.Cells[0].AddParagraph(l.Item.ToString()).Format.Alignment = ParagraphAlignment.Center;
                r.Cells[1].AddParagraph(l.ArticuloCode);
                r.Cells[2].AddParagraph(l.Descripcion);
                r.Cells[3].AddParagraph(l.Unidad).Format.Alignment = ParagraphAlignment.Center;
                r.Cells[4].AddParagraph(Q(l.Cantidad)).Format.Alignment = ParagraphAlignment.Right;
                r.Cells[5].AddParagraph(P(l.Precio)).Format.Alignment = ParagraphAlignment.Right;
                r.Cells[6].AddParagraph(N2(l.Descuento)).Format.Alignment = ParagraphAlignment.Right;
                r.Cells[7].AddParagraph(N2(l.Total)).Format.Alignment = ParagraphAlignment.Right;
            }

            // ---- Totales ----
            sec.AddParagraph().Format.SpaceAfter = Unit.FromCentimeter(0.1);
            var tot = sec.AddTable();
            tot.Format.Alignment = ParagraphAlignment.Right;
            tot.Rows.LeftIndent = Unit.FromCentimeter(11.5);
            tot.AddColumn(Unit.FromCentimeter(3.0));
            tot.AddColumn(Unit.FromCentimeter(3.5));
            void Fila(string etiqueta, decimal v, bool fuerte = false)
            {
                if (!fuerte && v == 0) return;
                var r = tot.AddRow();
                r.Format.Font.Bold = fuerte;
                r.Cells[0].AddParagraph(etiqueta);
                var p = r.Cells[1].AddParagraph($"{simbolo} {N2(v)}");
                p.Format.Alignment = ParagraphAlignment.Right;
                if (fuerte) r.Borders.Top.Width = 0.75;
            }
            Fila("Neto", o.Neto, true);
            Fila("IGV", o.Igv);
            Fila("No grabable", o.NoGravable);
            Fila("I. Renta", o.Renta);
            Fila("Fonavi", o.Fonavi);
            Fila("Servicio", o.Servicio);
            Fila("IGV exterior", o.IgvExterior);
            Fila("TOTAL", o.Total, true);

            // ---- Observaciones ----
            sec.AddParagraph().Format.SpaceAfter = Unit.FromCentimeter(0.2);
            var to = sec.AddTable();
            to.Borders.Width = 0.5;
            to.LeftPadding = 4;
            to.TopPadding = 3;
            to.BottomPadding = 3;
            to.AddColumn(Unit.FromCentimeter(18.0));
            var ro = to.AddRow();
            var po = ro.Cells[0].AddParagraph();
            po.AddFormattedText("Observaciones: ", TextFormat.Bold);
            po.AddText(o.Observaciones1 ?? string.Empty);
            if (!string.IsNullOrWhiteSpace(o.Observaciones2)) ro.Cells[0].AddParagraph(o.Observaciones2);
            if (!string.IsNullOrWhiteSpace(o.MotivoAnulacion))
            {
                var pa = ro.Cells[0].AddParagraph();
                pa.AddFormattedText("Motivo de anulación: ", TextFormat.Bold);
                pa.AddText(o.MotivoAnulacion);
            }

            // ---- Firmas ----
            sec.AddParagraph().Format.SpaceAfter = Unit.FromCentimeter(1.6);
            var tf = sec.AddTable();
            tf.AddColumn(Unit.FromCentimeter(6.0));
            tf.AddColumn(Unit.FromCentimeter(6.0));
            tf.AddColumn(Unit.FromCentimeter(6.0));
            var rf = tf.AddRow();
            void Firma(int i, string titulo, string? l2, string? l3)
            {
                rf.Cells[i].Borders.Top.Width = 0.75;
                rf.Cells[i].Borders.Left.Width = 0;
                var p = rf.Cells[i].AddParagraph(titulo);
                p.Format.Alignment = ParagraphAlignment.Center;
                if (!string.IsNullOrWhiteSpace(l2)) rf.Cells[i].AddParagraph(l2).Format.Alignment = ParagraphAlignment.Center;
                if (!string.IsNullOrWhiteSpace(l3)) rf.Cells[i].AddParagraph(l3).Format.Alignment = ParagraphAlignment.Center;
            }
            Firma(0, "Comprador", o.CreadoPor, null);
            Firma(1, "Aprobado por", o.AprobadoPor, o.FechaAprobacion is null ? null : FH(o.FechaAprobacion));
            Firma(2, "Proveedor (recibí conforme)", null, null);

            var renderer = new PdfDocumentRenderer { Document = doc };
            renderer.RenderDocument();
            using var stream = new MemoryStream();
            renderer.PdfDocument.Save(stream, false);
            return stream.ToArray();
        }
    }
}
