using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otp_lab_25
{
    public class ReplenishmentRequestRepository : IReplenishmentRequestRepository
    {
        private readonly DataContext _ctx;
        private readonly ILogger<ReplenishmentRequestRepository> _log;

        public ReplenishmentRequestRepository(
            DataContext ctx, ILogger<ReplenishmentRequestRepository> log)
        { _ctx = ctx; _log = log; }

        public IReadOnlyList<ReplenishmentRequest> GetAll() =>
            _ctx.ReplenishmentRequests.AsNoTracking().ToList();

        public ReplenishmentRequest GetById(int id) =>
            _ctx.ReplenishmentRequests.AsNoTracking().FirstOrDefault(r => r.Id == id);

        public void Add(ReplenishmentRequest request)
        {
            _log.LogInformation(
                "Add ReplenishmentRequest: ProductId={ProductId}", request.ProductId);

            try
            {
                _ctx.ReplenishmentRequests.Add(request);
                _ctx.SaveChanges();
                _log.LogInformation("ReplenishmentRequest Id={Id} added", request.Id);
            }
            catch (DbUpdateException ex)
            {
                _log.LogError(ex, "Failed to add ReplenishmentRequest for ProductId={ProductId}",
                    request.ProductId);
                throw new InvalidOperationException("Не удалось создать заявку (проверьте товар)", ex);
            }
        }

        public void Update(ReplenishmentRequest request)
        {
            _log.LogInformation("Update ReplenishmentRequest: Id={Id}", request.Id);

            var existing = _ctx.ReplenishmentRequests.Find(request.Id);
            if (existing == null)
            {
                _log.LogWarning("ReplenishmentRequest Id={Id} not found", request.Id);
                throw new InvalidOperationException($"Заявка {request.Id} не найдена");
            }

            existing.ProductId = request.ProductId;
            existing.RequestDate = request.RequestDate;
            existing.Quantity = request.Quantity;
            existing.Status=request.Status;
            existing.Product=request.Product;

            try
            {
                _ctx.SaveChanges();
                _log.LogInformation("ReplenishmentRequest Id={Id} updated", request.Id);
            }
            catch (DbUpdateException ex)
            {
                _log.LogError(ex, "Failed to update ReplenishmentRequest Id={Id}", request.Id);
                throw new InvalidOperationException("Не удалось обновить заявку", ex);
            }
        }

        public void Delete(int id)
        {
            _log.LogInformation("Delete ReplenishmentRequest: Id={Id}", id);

            var existing = _ctx.ReplenishmentRequests.Find(id);
            if (existing == null)
            {
                _log.LogWarning("ReplenishmentRequest Id={Id} not found", id);
                return;
            }

            try
            {
                _ctx.ReplenishmentRequests.Remove(existing);
                _ctx.SaveChanges();
                _log.LogInformation("ReplenishmentRequest Id={Id} deleted", id);
            }
            catch (DbUpdateException ex)
            {
                _log.LogError(ex, "Failed to delete ReplenishmentRequest Id={Id}", id);
                throw new InvalidOperationException("Не удалось удалить заявку", ex);
            }
        }
    }
}
