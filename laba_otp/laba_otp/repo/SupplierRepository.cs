using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otp_lab_25
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly DataContext _ctx;
        private readonly ILogger<SupplierRepository> _log;

        public SupplierRepository(DataContext ctx, ILogger<SupplierRepository> log)
        { _ctx = ctx; _log = log; }

        public IReadOnlyList<Supplier> GetAll() =>
            _ctx.Suppliers.AsNoTracking().ToList();

        public Supplier GetById(int id) =>
            _ctx.Suppliers.AsNoTracking().FirstOrDefault(s => s.Id == id);

        public void Add(Supplier supplier)
        {
            _log.LogInformation("Add Supplier: Name={Name}", supplier.Name);
            try
            {
                _ctx.Suppliers.Add(supplier);
                _ctx.SaveChanges();
                _log.LogInformation("Supplier Id={Id} added", supplier.Id);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to add Supplier {Name}", supplier.Name);
                throw new InvalidOperationException("Не удалось добавить поставщика", ex);
            }
        }

        public void Update(Supplier supplier)
        {
            _log.LogInformation("Update Supplier: Id={Id}", supplier.Id);

            var existing = _ctx.Suppliers.Find(supplier.Id);
            if (existing == null)
            {
                _log.LogWarning("Supplier Id={Id} not found", supplier.Id);
                throw new InvalidOperationException($"Поставщик {supplier.Id} не найден");
            }

            existing.Name = supplier.Name;                 

            try
            {
                _ctx.SaveChanges();
                _log.LogInformation("Supplier Id={Id} updated", supplier.Id);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to update Supplier Id={Id}", supplier.Id);
                throw new InvalidOperationException("Не удалось обновить поставщика", ex);
            }
        }

        public void Delete(int id)
        {
            _log.LogInformation("Delete Supplier: Id={Id}", id);

            var existing = _ctx.Suppliers.Find(id);
            if (existing == null) return;

            var hasBatches = _ctx.ProductBatches.Any(pb => pb.SupplierId == id);
            if (hasBatches)
            {
                _log.LogWarning("Cannot delete Supplier Id={Id}: has batches", id);
                throw new InvalidOperationException("Нельзя удалить поставщика: от него есть поставки товаров.");
            }

            try
            {
                _ctx.Suppliers.Remove(existing);
                _ctx.SaveChanges();
                _log.LogInformation("Supplier Id={Id} deleted", id);
            }
            catch (Exception ex)
            {
                _ctx.Entry(existing).State = EntityState.Unchanged;
                _log.LogError(ex, "Cannot delete Supplier Id={Id}", id);
                throw new InvalidOperationException("Не удалось удалить поставщика из-за ошибки базы данных.", ex);
            }
        }
    }
}
