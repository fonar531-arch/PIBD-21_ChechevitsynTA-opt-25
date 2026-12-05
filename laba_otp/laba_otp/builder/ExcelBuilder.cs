using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace otp_lab_25
{
    public class ExcelBuilder : IDisposable
    {
        private const uint TitleStyle = 1;
        private const uint HeaderStyle = 2;
        private const uint TextStyle = 3;
        private const uint BoldStyle = 4;

        private readonly SpreadsheetDocument _doc;
        private readonly WorkbookPart _workbookPart;
        private readonly WorksheetPart _worksheetPart;
        private readonly SheetData _sheetData;
        private uint _rowIndex = 1;

        public ExcelBuilder(string filePath, string sheetName = "Отчет")
        {
            _doc = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
            _workbookPart = _doc.AddWorkbookPart();
            _workbookPart.Workbook = new Workbook();

            _worksheetPart = _workbookPart.AddNewPart<WorksheetPart>();
            _worksheetPart.Worksheet = new Worksheet(new SheetData());
            _sheetData = _worksheetPart.Worksheet.GetFirstChild<SheetData>()!;

            _workbookPart.Workbook.AppendChild(new Sheets()).AppendChild(new Sheet
            {
                Id = _workbookPart.GetIdOfPart(_worksheetPart),
                SheetId = 1,
                Name = sheetName
            });

            var stylesPart = _workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = BuildStylesheet();
            stylesPart.Stylesheet.Save();
        }

        private static Stylesheet BuildStylesheet()
        {
            var fonts = new Fonts();
            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font());
            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font(new FontSize { Val = 14D }, new Bold()));
            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold()));
            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font());
            fonts.Count = 4;

            var fills = new Fills();
            fills.Append(new Fill(new PatternFill { PatternType = PatternValues.None }));
            fills.Append(new Fill(new PatternFill { PatternType = PatternValues.Gray125 }));
            fills.Append(new Fill(new PatternFill
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new ForegroundColor { Rgb = "FFD9D9D9" }
            }));
            fills.Count = 3;

            var borders = new Borders();
            borders.Append(new Border());
            borders.Count = 1;

            var cellFormats = new CellFormats();
            cellFormats.Append(new CellFormat { FontId = 0, FillId = 0, BorderId = 0 });
            cellFormats.Append(new CellFormat
            {
                FontId = 1,
                FillId = 0,
                BorderId = 0,
                Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center }
            });
            cellFormats.Append(new CellFormat
            {
                FontId = 2,
                FillId = 2,
                BorderId = 0,
                Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center }
            });
            cellFormats.Append(new CellFormat { FontId = 3, FillId = 0, BorderId = 0 });
            cellFormats.Append(new CellFormat { FontId = 2, FillId = 0, BorderId = 0 });
            cellFormats.Count = 5;

            var ss = new Stylesheet();
            ss.Append(fonts);
            ss.Append(fills);
            ss.Append(borders);
            ss.Append(cellFormats);
            return ss;
        }

        public ExcelBuilder AddTitle(string text)
        {
            AppendRow(new[] { (object)text }, TitleStyle);
            return this;
        }

        public ExcelBuilder AddText(string text)
        {
            AppendRow(new[] { (object)text }, TextStyle);
            return this;
        }

        public ExcelBuilder AddTable(IReadOnlyList<string> headers, IReadOnlyList<object[]> rows)
        {
            if (headers == null || headers.Count == 0)
                throw new ArgumentException("Колонки не заданы", nameof(headers));

            foreach (var (header, index) in headers.Select((h, i) => (h, i)))
            {
                if (string.IsNullOrWhiteSpace(header))
                    throw new InvalidOperationException($"Пустое имя колонки #{index}");
            }

            AppendRow(headers.Select(h => (object)h).ToArray(), HeaderStyle);

            foreach (var row in rows)
            {
                if (row.Length != headers.Count)
                    throw new InvalidOperationException(
                        $"Несовпадение колонок: ожидалось {headers.Count}, получено {row.Length}");
                AppendRow(row, TextStyle);
            }
            return this;
        }

        public ExcelBuilder AddTotalsRow(IReadOnlyList<object> values)
        {
            AppendRow(values.ToArray(), BoldStyle);
            return this;
        }

        private void AppendRow(IReadOnlyList<object> values, uint style)
        {
            var row = new Row { RowIndex = _rowIndex };
            for (int i = 0; i < values.Count; i++)
            {
                row.Append(CreateCell(values[i], style));
            }
            _sheetData.Append(row);
            _rowIndex++;
        }

        private static Cell CreateCell(object? value, uint style)
        {
            var cell = new Cell { StyleIndex = style };
            if (value is null) return cell;

            switch (value)
            {
                case string s:
                    cell.DataType = CellValues.InlineString;
                    cell.Append(new InlineString(new Text(s)));
                    break;
                case int i:
                    cell.DataType = CellValues.Number;
                    cell.Append(new CellValue(i.ToString(CultureInfo.InvariantCulture)));
                    break;
                case decimal d:
                    cell.DataType = CellValues.Number;
                    cell.Append(new CellValue(d.ToString("0.00", CultureInfo.InvariantCulture)));
                    break;
                case double db:
                    cell.DataType = CellValues.Number;
                    cell.Append(new CellValue(db.ToString("0.00", CultureInfo.InvariantCulture)));
                    break;
                case DateTime dt:
                    cell.DataType = CellValues.InlineString;
                    cell.Append(new InlineString(new Text(dt.ToString("dd.MM.yyyy"))));
                    break;
                default:
                    cell.DataType = CellValues.InlineString;
                    cell.Append(new InlineString(new Text(value.ToString() ?? "")));
                    break;
            }
            return cell;
        }

        public void Save()
        {
            _worksheetPart.Worksheet.Save();
            _workbookPart.Workbook.Save();
            _doc.Dispose();
        }

        public void Dispose() => _doc.Dispose();
    }
}