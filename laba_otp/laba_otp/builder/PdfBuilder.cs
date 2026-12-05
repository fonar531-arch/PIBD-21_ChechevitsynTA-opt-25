using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;

namespace otp_lab_25
{
    public class PdfBuilder : IDisposable
    {
        private readonly Document _doc;
        private readonly Section _section;

        static PdfBuilder()
        {
            try
            {
                PdfSharp.Fonts.GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            }
            catch {}
        }

        public PdfBuilder()
        {
            _doc = new Document();
            _doc.Info.Title = "Отчет";
            _doc.Styles["Normal"]!.Font.Name = "Times New Roman";
            _doc.Styles["Normal"]!.Font.Size = 11;
            _section = _doc.AddSection();
            _section.PageSetup.TopMargin = "2cm";
            _section.PageSetup.BottomMargin = "2cm";
            _section.PageSetup.LeftMargin = "2cm";
            _section.PageSetup.RightMargin = "2cm";
        }

        public PdfBuilder AddTitle(string text)
        {
            var p = _section.AddParagraph(text);
            p.Format.Font.Bold = true;
            p.Format.Font.Size = 18;
            p.Format.Alignment = ParagraphAlignment.Center;
            p.Format.SpaceAfter = "0.4cm";
            return this;
        }

        public PdfBuilder AddText(string text)
        {
            var p = _section.AddParagraph(text);
            p.Format.Font.Size = 12;
            p.Format.SpaceAfter = "0.25cm";
            return this;
        }

        public PdfBuilder AddPieChart(IEnumerable<(string Label, double Value)> data)
        {
            var items = data.Where(d => d.Value > 0).ToList();
            if (items.Count == 0)
            {
                AddText("Нет данных для построения диаграммы.");
                return this;
            }

            var chart = _section.AddChart(ChartType.Pie2D);
            chart.Width = Unit.FromCentimeter(15);
            chart.Height = Unit.FromCentimeter(10);
            chart.Format.Font.Name = "Times New Roman";
            chart.Format.Font.Size = 9;
            chart.PlotArea.LineFormat.Visible = false;

            var series = chart.SeriesCollection.AddSeries();
            series.Add(items.Select(i => i.Value).ToArray());

            var xSeries = chart.XValues.AddXSeries();
            xSeries.Add(items.Select(i => i.Label).ToArray());

            return this;
        }

        public PdfBuilder AddPageBreak()
        {
            _section.AddPageBreak();
            return this;
        }

        public void Save(string filePath)
        {
            var renderer = new PdfDocumentRenderer();
            renderer.Document = _doc;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
            renderer.PdfDocument.Close();
        }

        public void Dispose() { }
    }
}