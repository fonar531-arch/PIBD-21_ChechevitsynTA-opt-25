using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otp_lab_25
{
    public class SaleRepository : ISaleRepository
    {
        private readonly DataContext _ctx;
        private readonly ILogger<SaleRepository> _log;

        public SaleRepository(DataContext ctx, ILogger<SaleRepository> log)
        { _ctx = ctx; _log = log; }

        public IReadOnlyList<Sale> GetAll() =>
            _ctx.Sales.AsNoTracking().Include(s => s.Items).ToList();

        public Sale GetById(int id) =>
            _ctx.Sales.AsNoTracking().Include(s => s.Items).FirstOrDefault(s => s.Id == id);

        public void Add(Sale sale)
        {
            _log.LogInformation("Add Sale: Id={Id}, Items={Count}",
                sale.Id, sale.Items?.Count ?? 0);

            using var tx = _ctx.Database.BeginTransaction();
            try
            {
                foreach (var item in sale.Items)
                {
                    var batch = _ctx.ProductBatches.Find(item.ProductBatchId);

                    if (batch == null)
                        throw new InvalidOperationException($"Партия с ID {item.ProductBatchId} не найдена в базе.");

                    if (batch.Quantity < item.Quantity)
                        throw new InvalidOperationException($"Недостаточно товара в партии {batch.Id}. В наличии: {batch.Quantity}.");

                    batch.Quantity -= item.Quantity;
                }
                _ctx.Sales.Add(sale); 
                _ctx.SaveChanges();
                tx.Commit();
                _log.LogInformation("Sale Id={Id} created with {Count} items",
                    sale.Id, sale.Items?.Count ?? 0);
            }
            catch (Exception ex)
            {
                tx.Rollback();
                _log.LogError(ex, "Failed to create Sale {Id}", sale.Id);
                throw new InvalidOperationException(
                    "Не удалось оформить продажу (проверьте партии и количество)", ex);
            }
        }

        public void Delete(int id)
        {
            _log.LogInformation("Delete Sale: Id={Id}", id);

            var sale = _ctx.Sales.Include(s => s.Items).FirstOrDefault(s => s.Id == id);
            if (sale == null)
            {
                _log.LogWarning("Sale Id={Id} not found", id);
                return;
            }

            using var tx = _ctx.Database.BeginTransaction();
            try
            {
                _ctx.Sales.Remove(sale);   // SaleItem удалятся по Cascade
                _ctx.SaveChanges();
                tx.Commit();
                _log.LogInformation("Sale Id={Id} deleted with {Count} items",
                    id, sale.Items.Count);
            }
            catch (Exception ex)
            {
                tx.Rollback();
                _log.LogError(ex, "Failed to delete Sale Id={Id}", id);
                throw new InvalidOperationException("Не удалось удалить продажу", ex);
            }
        }
    }
}
