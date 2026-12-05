using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace otp_lab_25
{
    public class ProductBatchRepository : IProductBatchRepository
    {
        private readonly DataContext _ctx;
        private readonly ILogger<ProductBatchRepository> _log;
        public ProductBatchRepository(DataContext ctx, ILogger<ProductBatchRepository> log)
        { _ctx = ctx; _log = log; }

        public IReadOnlyList<ProductBatch> GetAll() => _ctx.ProductBatches.AsNoTracking().ToList();
        public ProductBatch GetById(int id) => _ctx.ProductBatches.AsNoTracking().FirstOrDefault(b => b.Id == id);
        public void Add(ProductBatch pb)
        {
            _log.LogInformation(
                "Add ProductBatch: ProductId={ProductId}, SupplierId={SupplierId}, Qty={Qty}, Price={Price}",
                pb.ProductId, pb.SupplierId, pb.Quantity, pb.PurchasePrice);

            try
            {
                MessageBox.Show("1");

                _ctx.ProductBatches.Add(pb);
                MessageBox.Show("2");
                _ctx.SaveChanges();
                MessageBox.Show("3");

                _log.LogInformation("ProductBatch Id={Id} added", pb.Id);
                MessageBox.Show("4");

            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to add ProductBatch for ProductId={ProductId}", pb.ProductId);
                throw new InvalidOperationException("Не удалось добавить партию (проверьте товар и поставщика)", ex);
            }
        }

        public void Update(ProductBatch pb)
        {
            _log.LogInformation("Update ProductBatch: Id={Id}", pb.Id);
            var existing = _ctx.ProductBatches.Find(pb.Id);
            if (existing == null)
            {
                _log.LogWarning("ProductBatch Id={Id} not found, cannot update", pb.Id);
                throw new InvalidOperationException($"Партия {pb.Id} не найдена");
            }
            existing.ProductId = pb.ProductId;
            existing.SupplierId = pb.SupplierId;
            existing.Quantity = pb.Quantity;
            existing.PurchasePrice = pb.PurchasePrice;
            existing.ReceiptDate = pb.ReceiptDate;
            existing.ExpiryDate = pb.ExpiryDate;
            try
            {
                _ctx.SaveChanges();
                _log.LogInformation("ProductBatch Id={Id} updated", pb.Id);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to update ProductBatch Id={Id}", pb.Id);
                throw new InvalidOperationException("Не удалось обновить партию", ex);
            }
        }


        public void Delete(ProductBatch batch)
        {
            if (batch == null)
            {
                _log.LogWarning("Batch with Id={Id} not found, nothing to delete", batch.Id);
                return;
            }
            Delete(batch.Id);
        }

        public void Delete(int id)
        {
            _log.LogInformation("Delete Batch: Id={Id}", id);

            var existing = _ctx.ProductBatches.Find(id);
            if (existing == null)
            {
                _log.LogWarning("Batch with Id={Id} not found, nothing to delete", id);
                return;
            }
            try
            {
                _ctx.ProductBatches.Remove(existing);
                _ctx.SaveChanges();
                _log.LogInformation("Batch Id={Id} deleted", id);

            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Cannot delete batch Id={Id}: referenced by sale items", id);
                throw new InvalidOperationException("Нельзя удалить партию: она уже использована в продажах", ex);
            }
        }

    }
}
