using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace otp_lab_25
{
    public class ReportDataProvider : IReportDataProvider
    {
        private readonly DataContext _ctx;
        public ReportDataProvider(DataContext ctx) { _ctx = ctx; }

        public IReadOnlyList<Product> GetProducts() =>
            _ctx.Products.AsNoTracking().Include(p => p.Category).ToList();

        public IReadOnlyList<ProductBatch> GetBatchesByProduct(int productId, DateTime from, DateTime to) =>
            _ctx.ProductBatches.AsNoTracking()
                .Include(b => b.Product)
                .Include(b => b.Supplier)
                .Where(b => b.ProductId == productId
                         && b.ReceiptDate >= from
                         && b.ReceiptDate <= to)
                .ToList();

        public IReadOnlyList<SaleItem> GetSaleItemsByProduct(int productId, DateTime from, DateTime to) =>
            _ctx.SaleItems.AsNoTracking()
                .Include(si => si.Sale)
                .Include(si => si.ProductBatch)
                .Where(si => si.ProductBatch.ProductId == productId
                          && si.Sale.SaleDate >= from
                          && si.Sale.SaleDate <= to)
                .ToList();

        public IReadOnlyList<ReplenishmentRequest> GetRequestsByProduct(int productId, DateTime from, DateTime to) =>
            _ctx.ReplenishmentRequests.AsNoTracking()
                .Where(r => r.ProductId == productId
                         && r.RequestDate >= from
                         && r.RequestDate <= to)
                .ToList();

        public IReadOnlyList<SaleItem> GetSaleItemsByDate(DateTime date) =>
            _ctx.SaleItems.AsNoTracking()
                .Include(si => si.Sale)
                .Include(si => si.ProductBatch)
                    .ThenInclude(pb => pb.Product)
                        .ThenInclude(p => p.Category)
                .Where(si => si.Sale.SaleDate.Date == date.Date)
                .ToList();
    }
}