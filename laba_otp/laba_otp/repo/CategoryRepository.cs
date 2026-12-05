using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otp_lab_25
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly DataContext _ctx;
        private readonly ILogger<CategoryRepository> _log;
        public CategoryRepository(DataContext ctx, ILogger<CategoryRepository> log)
        { _ctx = ctx; _log = log; }

        public IReadOnlyList<Category> GetAll() => _ctx.Categories.AsNoTracking().ToList();
        public Category GetById(int id) => _ctx.Categories.AsNoTracking().FirstOrDefault(c => c.Id == id);

        public void Add(Category category)
        {
            _log.LogInformation("Add Category: Name={Name}", category.Name);
            try
            {
                _ctx.Categories.Add(category);
                _ctx.SaveChanges();
                _log.LogInformation("Category Id={Id} added", category.Id);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to add Category {Name}", category.Name);
                throw new InvalidOperationException($"Не удалось добавить категорию: {ex.Message}", ex);
            }
        }
        public void Update(Category category)
        {
            _log.LogInformation("Update Category: Id={Id}", category.Id);

            var existing = _ctx.Categories.Find(category.Id);
            if (existing == null)
            {
                _log.LogWarning("Category Id={Id} not found", category.Id);
                throw new InvalidOperationException($"Категория {category.Id} не найдена");
            }

            existing.Name = category.Name;                  // ← сверь с моделью

            try
            {
                _ctx.SaveChanges();
                _log.LogInformation("Category Id={Id} updated", category.Id);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to update Category Id={Id}", category.Id);
                throw new InvalidOperationException("Не удалось обновить категорию", ex);
            }
        }

        public void Delete(int id)
        {
            _log.LogInformation("Delete Category: Id={Id}", id);

            var existing = _ctx.Categories.Find(id);
            if (existing == null)
            {
                _log.LogWarning("Category Id={Id} not found", id);
                return;
            }

            try
            {
                _ctx.Categories.Remove(existing);
                _ctx.SaveChanges();
                _log.LogInformation("Category Id={Id} deleted", id);
            }
            catch (Exception ex)
            {
                _ctx.Entry(existing).State = EntityState.Unchanged;

                _log.LogError(ex, "Cannot delete Category Id={Id}: referenced by products", id);
                throw new InvalidOperationException("Нельзя удалить категорию: в ней есть товары", ex);
            }
        }
      
    }
}
