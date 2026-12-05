using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace otp_lab_25
{
    public class ReportExcel
    {
        private readonly IReportDataProvider _data;
        private readonly IProductRepository _products;
        private readonly ILogger<ReportExcel> _log;

        public ReportExcel(IReportDataProvider data, IProductRepository products, ILogger<ReportExcel> log)
        {
            _data = data; _products = products; _log = log;
        }

        public void Build(string filePath, int productId, DateTime from, DateTime to)
        {
            _log.LogInformation(
                "Excel-отчет: file={File}, ProductId={ProductId}, From={From}, To={To}",
                filePath, productId, from, to);

            try
            {
                var product = _products.GetById(productId)
                    ?? throw new InvalidOperationException($"Товар #{productId} не найден");

                var ops = new List<OpRow>();

                // Приход (партии)
                ops.AddRange(_data.GetBatchesByProduct(productId, from, to).Select(b => new OpRow
                {
                    Date = b.ReceiptDate,
                    Kind = "Приход",
                    Doc = $"Партия #{b.Id} (поставщик #{b.SupplierId})",
                    Qty = b.Quantity,
                    Amount = b.Quantity * b.PurchasePrice
                }));

                // Продажи
                ops.AddRange(_data.GetSaleItemsByProduct(productId, from, to).Select(si => new OpRow
                {
                    Date = si.Sale.SaleDate,
                    Kind = "Продажа",
                    Doc = $"Продажа #{si.SaleId} (партия #{si.ProductBatchId})",
                    Qty = si.Quantity,
                    Amount = si.Quantity * si.UnitPrice
                }));

                // Заявки
                ops.AddRange(_data.GetRequestsByProduct(productId, from, to).Select(r => new OpRow
                {
                    Date = r.RequestDate,
                    Kind = "Заявка",
                    Doc = $"Заявка #{r.Id} ({r.Status})",
                    Qty = r.Quantity,
                    Amount = 0m
                }));

                var ordered = ops.OrderBy(o => o.Date).ToList();

                // Итоги через LINQ
                var sumQty = ordered.Sum(o => o.Qty);
                var sumAmount = ordered.Sum(o => o.Amount);

                using var b = new ExcelBuilder(filePath, "Отчет");
                b.AddTitle($"Отчет по товару: {product.Name}");
                b.AddText($"Период: {from:dd.MM.yyyy} — {to:dd.MM.yyyy}");
                b.AddText($"Категория ID: {product.CategoryId}, Тип: {product.Type}");
                b.AddText("");

                var rows = ordered
                    .Select(o => new object[]
                    {
                        o.Date,
                        o.Kind,
                        o.Doc,
                        o.Qty,
                        o.Amount
                    })
                    .ToList();

                b.AddTable(
                    new[] { "Дата", "Операция", "Документ", "Количество", "Сумма" },
                    rows);

                b.AddTotalsRow(new object[] { "ИТОГО", "", "", sumQty, sumAmount });
                b.Save();

                _log.LogInformation("Excel-отчет сформирован: {File}", filePath);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Ошибка Excel-отчета: {File}", filePath);
                throw;
            }
        }

        private class OpRow
        {
            public DateTime Date { get; set; }
            public string Kind { get; set; } = "";
            public string Doc { get; set; } = "";
            public int Qty { get; set; }
            public decimal Amount { get; set; }
        }
    }
}