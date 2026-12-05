using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;

namespace otp_lab_25
{
    public class WordBuilder : IDisposable
    {
        private readonly WordprocessingDocument _doc;
        private readonly Body _body;
        private const string FontName = "Times New Roman";

        public WordBuilder(string filePath)
        {
            _doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var main = _doc.AddMainDocumentPart();
            main.Document = new Document();
            _body = new Body();
            main.Document.Append(_body);
        }

        public WordBuilder AddHeading(string text, bool bold = true, int sizeHalfPts = 32)
        {
            var rp = new RunProperties();
            if (bold) rp.Append(new Bold());
            rp.Append(new FontSize { Val = sizeHalfPts.ToString() });
            rp.Append(Fonts());
            _body.Append(new Paragraph(
                new ParagraphProperties(new Justification { Val = JustificationValues.Center }),
                new Run(rp, new Text(text))));
            return this;
        }

        public WordBuilder AddText(string text)
        {
            var rp = new RunProperties(Fonts(), new FontSize { Val = "24" });
            _body.Append(new Paragraph(new Run(rp, new Text(text))));
            return this;
        }

        public WordBuilder AddTable(
            IReadOnlyList<string> headers,
            IReadOnlyList<string[]> rows,
            int maxRows = 1000,
            int[]? columnWidthsTwips = null)
        {
            if (headers == null || headers.Count == 0)
                throw new ArgumentException("Заголовки не заданы", nameof(headers));

            _ = headers.First();

            var table = new Table();
            table.AppendChild(new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }),
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct }));

            var headerRow = new TableRow();
            for (int i = 0; i < headers.Count; i++)
            {
                var cell = new TableCell();
                if (columnWidthsTwips != null && i < columnWidthsTwips.Length)
                {
                    cell.AppendChild(new TableCellProperties(
                        new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = columnWidthsTwips[i].ToString() }));
                }
                var rp = new RunProperties(new Bold(), Fonts());
                cell.AppendChild(new Paragraph(new Run(rp, new Text(headers[i] ?? ""))));
                headerRow.AppendChild(cell);
            }
            table.AppendChild(headerRow);

            var data = rows.Select(r => r.Select(c => c ?? "").ToArray()).ToList();
            foreach (var rowData in data.Take(maxRows))
            {
                var row = new TableRow();
                foreach (var value in rowData)
                {
                    row.AppendChild(new TableCell(new Paragraph(
                        new Run(new RunProperties(Fonts()), new Text(value)))));
                }
                table.AppendChild(row);
            }

            _body.Append(table);

            if (rows.Count > maxRows)
            {
                var hidden = rows.Skip(maxRows).Count();
                _body.Append(new Paragraph(new Run(
                    new RunProperties(new Italic(), Fonts()),
                    new Text($"… ещё {hidden} строк не показано"))));
            }

            _body.Append(new Paragraph());
            return this;
        }

        private static RunFonts Fonts() => new RunFonts
        {
            Ascii = FontName,
            HighAnsi = FontName,
            EastAsia = FontName,
            ComplexScript = FontName
        };

        public void Save()
        {
            _doc.MainDocumentPart!.Document.Save();
            _doc.Dispose();
        }

        public void Dispose() => _doc.Dispose();
    }
}