using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otp_lab_25
{
    public class SaleItemRepository : ISaleItemRepository
    {
        private readonly DataContext _ctx;
        private readonly ILogger<SaleItemRepository> _log;

        public SaleItemRepository(DataContext ctx, ILogger<SaleItemRepository> log)
        { _ctx = ctx; _log = log; }

        public IReadOnlyList<SaleItem> GetAll() =>
            _ctx.SaleItems.AsNoTracking().ToList();

        public IReadOnlyList<SaleItem> GetBySaleId(int saleId) =>_ctx.SaleItems.AsNoTracking().Where(si => si.SaleId == saleId).ToList();

        public SaleItem GetById(int id) =>
            _ctx.SaleItems.AsNoTracking().FirstOrDefault(si => si.Id == id);

        public void Add(SaleItem item)
        {
            _log.LogInformation(
                "Add SaleItem: SaleId={SaleId}, ProductBatchId={BatchId}, Qty={Qty}, Price={Price}",
                item.SaleId, item.ProductBatchId, item.Quantity, item.UnitPrice);

            try
            {
                _ctx.SaleItems.Add(item);
                _ctx.SaveChanges();
                _log.LogInformation("SaleItem Id={Id} added", item.Id);
            }
            catch (DbUpdateException ex)
            {
                _log.LogError(ex, "Failed to add SaleItem for SaleId={SaleId}", item.SaleId);
                throw new InvalidOperationException(
                    "Не удалось добавить позицию (проверьте партию)", ex);
            }
        }

        public void Delete(int id)
        {
            _log.LogInformation("Delete SaleItem: Id={Id}", id);

            var existing = _ctx.SaleItems.Find(id);
            if (existing == null)
            {
                _log.LogWarning("SaleItem Id={Id} not found", id);
                return;
            }

            try
            {
                _ctx.SaleItems.Remove(existing);
                _ctx.SaveChanges();
                _log.LogInformation("SaleItem Id={Id} deleted", id);
            }
            catch (DbUpdateException ex)
            {
                _log.LogError(ex, "Failed to delete SaleItem Id={Id}", id);
                throw new InvalidOperationException("Не удалось удалить позицию", ex);
            }
        }
    }
}
