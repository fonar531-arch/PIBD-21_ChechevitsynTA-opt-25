using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otp_lab_25
{
    public class ProductRepository : IProductRepository
    {
        private readonly DataContext _ctx;
        private readonly ILogger<ProductRepository> _log;

        public ProductRepository(DataContext ctx, ILogger<ProductRepository> log)
        { _ctx = ctx; _log = log; }

        public IReadOnlyList<Product> GetAll() =>
            _ctx.Products.AsNoTracking().ToList();

        public Product GetById(int id) =>
            _ctx.Products.AsNoTracking().FirstOrDefault(p => p.Id == id);

        public void Add(Product product)
        {
            _log.LogInformation("Add Product: Name={Name}, CategoryId={CategoryId}, Price={Price}",
                product.Name, product.CategoryId, product.Price);
            try
            {
                _ctx.Products.Add(product);
                _ctx.SaveChanges();
                _log.LogInformation("Product Id={Id} added", product.Id);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to add Product {Name}", product.Name);
                throw new InvalidOperationException("Не удалось добавить товар (проверьте категорию)", ex);
            }
        }

        public void Update(Product product)
        {
            _log.LogInformation("Update Product: Id={Id}", product.Id);

            var existing = _ctx.Products.Find(product.Id);
            if (existing == null)
            {
                _log.LogWarning("Product Id={Id} not found", product.Id);
                throw new InvalidOperationException($"Товар {product.Id} не найден");
            }

            existing.Name = product.Name;
            existing.CategoryId = product.CategoryId;
            existing.Price = product.Price;

            try
            {
                _ctx.SaveChanges();
                _log.LogInformation("Product Id={Id} updated", product.Id);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to update Product Id={Id}", product.Id);
                throw new InvalidOperationException("Не удалось обновить товар", ex);
            }
        }

        public void Delete(int id)
        {
            var existing = _ctx.Products.Find(id);
            if (existing == null) return;

            if (_ctx.ProductBatches.Any(pb => pb.ProductId == id))
                throw new InvalidOperationException("Нельзя удалить товар: на складе есть его партии.");

            if (_ctx.ReplenishmentRequests.Any(r => r.ProductId == id))
                throw new InvalidOperationException("Нельзя удалить товар: по нему есть заявки на пополнение.");

            try
            {
                _ctx.Products.Remove(existing);
                _ctx.SaveChanges();
            }
            catch (Exception ex)
            {
                _ctx.Entry(existing).State = EntityState.Unchanged;
                throw new InvalidOperationException("Ошибка при удалении товара.", ex);
            }
        }
    }
}
