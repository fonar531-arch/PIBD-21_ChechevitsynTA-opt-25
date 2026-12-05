using Microsoft.Extensions.Logging;
using System;
using System.Linq;

namespace otp_lab_25
{
    public class ReportPdf
    {
        private readonly IReportDataProvider _data;
        private readonly ILogger<ReportPdf> _log;

        public ReportPdf(IReportDataProvider data, ILogger<ReportPdf> log)
        {
            _data = data; _log = log;
        }

        public void Build(string filePath, DateTime date)
        {
            _log.LogInformation("PDF-отчет: file={File}, Date={Date}", filePath, date);

            try
            {
                var items = _data.GetSaleItemsByDate(date);

                var byCategory = items
                    .Where(i => i.ProductBatch?.Product?.Category != null)
                    .GroupBy(i => i.ProductBatch.Product.Category.Name)
                    .Select(g => new
                    {
                        Category = g.Key,
                        Qty = g.Sum(i => i.Quantity),
                        Amount = g.Sum(i => i.Quantity * i.UnitPrice)
                    })
                    .OrderByDescending(x => x.Amount)
                    .ToList();

                using var b = new PdfBuilder();
                b.AddTitle($"Продажи за {date:dd.MM.yyyy}");
                b.AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
                b.AddText($"Всего позиций: {items.Count}; категорий: {byCategory.Count}");
                b.AddText("");

                if (byCategory.Count == 0)
                {
                    b.AddText("За выбранную дату продаж не найдено.");
                }
                else
                {
                    b.AddText("Распределение продаж по категориям (по сумме):");
                    b.AddPieChart(byCategory.Select(c => (c.Category, (double)c.Amount)));
                    b.AddText("");
                    b.AddText("Детализация:");
                    foreach (var c in byCategory)
                        b.AddText($"  • {c.Category}: {c.Qty} шт. на сумму {c.Amount:F2} руб.");
                    b.AddText($"Итого: {byCategory.Sum(c => c.Amount):F2} руб.");
                }

                b.Save(filePath);
                _log.LogInformation("PDF-отчет сформирован: {File}", filePath);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Ошибка PDF-отчета: {File}", filePath);
                throw;
            }
        }
    }
}