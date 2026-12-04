using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otp_lab_25
{
    public class SaleItem
    {
        public int Id { get;  set; }
        public int SaleId { get;  set; }
        public int ProductBatchId { get;  set; }
        public int Quantity { get;  set; }
        public decimal UnitPrice { get;  set; }

        protected SaleItem() { }

        public Sale Sale { get; internal set; }
        public ProductBatch ProductBatch { get; internal set; }

        public static SaleItem Create(
            int saleId,
            int productBatchId,
            int quantity,
            decimal unitPrice)
        {
            if (saleId == 0)
                throw new ArgumentOutOfRangeException(nameof(saleId), "Идентификатор продажи должен быть больше нуля.");

            if (productBatchId <= 0)
                throw new ArgumentOutOfRangeException(nameof(productBatchId), "Идентификатор партии товара должен быть больше нуля.");

            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Количество должно быть больше нуля.");

            if (unitPrice < 0)
                throw new ArgumentOutOfRangeException(nameof(unitPrice), "Цена продажи не может быть отрицательной.");

            return new SaleItem
            {
                SaleId = saleId,
                ProductBatchId = productBatchId,
                Quantity = quantity,
                UnitPrice = unitPrice
            };
        }

        public decimal GetTotal()
        {
            return Quantity * UnitPrice;
        }
    }
}
