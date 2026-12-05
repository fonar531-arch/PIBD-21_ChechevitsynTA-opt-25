using Microsoft.Extensions.Logging;
using System;
using System.Linq;

namespace otp_lab_25
{
    public class ReportWord
    {
        private readonly ICategoryRepository _categories;
        private readonly ISupplierRepository _suppliers;
        private readonly IProductRepository _products;
        private readonly ILogger<ReportWord> _log;

        public ReportWord(
            ICategoryRepository categories,
            ISupplierRepository suppliers,
            IProductRepository products,
            ILogger<ReportWord> log)
        {
            _categories = categories; _suppliers = suppliers; _products = products; _log = log;
        }

        public void Build(string filePath, bool includeCategories, bool includeSuppliers, bool includeProducts)
        {
            _log.LogInformation(
                "Word-отчет: file={File}, Categories={C}, Suppliers={S}, Products={P}",
                filePath, includeCategories, includeSuppliers, includeProducts);

            try
            {
                using var b = new WordBuilder(filePath);
                b.AddHeading("Выгрузка справочников");
                b.AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
                b.AddText("");

                if (includeCategories)
                {
                    var rows = _categories.GetAll()
                        .OrderBy(c => c.Name)
                        .Select(c => new[] { c.Id.ToString(), c.Name })
                        .ToList();
                    b.AddHeading("Категории", sizeHalfPts: 28);
                    b.AddTable(new[] { "Id", "Название" }, rows, columnWidthsTwips: new[] { 1200, 5000 });
                }

                if (includeSuppliers)
                {
                    var rows = _suppliers.GetAll()
                        .OrderBy(s => s.Name)
                        .Select(s => new[] { s.Id.ToString(), s.Name })
                        .ToList();
                    b.AddHeading("Поставщики", sizeHalfPts: 28);
                    b.AddTable(new[] { "Id", "Название" }, rows, columnWidthsTwips: new[] { 1200, 5000 });
                }

                if (includeProducts)
                {
                    var rows = _products.GetAll()
                        .OrderBy(p => p.Name)
                        .Select(p => new[]
                        {
                            p.Id.ToString(),
                            p.Name,
                            p.CategoryId.ToString(),
                            p.Type.ToString(),
                            p.Price.ToString("F2"),
                            p.StockNorm.ToString(),
                            p.StorageConditions.ToString()
                        }).ToList();
                    b.AddHeading("Товары", sizeHalfPts: 28);
                    b.AddTable(
                        new[] { "Id", "Название", "Категория", "Тип", "Цена", "Норма", "Условия" },
                        rows,
                        columnWidthsTwips: new[] { 700, 2500, 1000, 1000, 1000, 800, 2000 });
                }

                b.Save();
                _log.LogInformation("Word-отчет сформирован: {File}", filePath);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Ошибка Word-отчета: {File}", filePath);
                throw;
            }
        }
    }
}