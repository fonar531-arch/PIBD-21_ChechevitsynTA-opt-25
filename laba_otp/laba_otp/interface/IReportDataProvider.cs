using System;
using System.Collections.Generic;

namespace otp_lab_25
{
    public interface IReportDataProvider
    {
        IReadOnlyList<Product> GetProducts();

        IReadOnlyList<ProductBatch> GetBatchesByProduct(int productId, DateTime from, DateTime to);
        IReadOnlyList<SaleItem> GetSaleItemsByProduct(int productId, DateTime from, DateTime to);
        IReadOnlyList<ReplenishmentRequest> GetRequestsByProduct(int productId, DateTime from, DateTime to);

        IReadOnlyList<SaleItem> GetSaleItemsByDate(DateTime date);
    }
}