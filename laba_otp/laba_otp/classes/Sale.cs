using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otp_lab_25
{
    public class Sale
    {

        public int Id { get;  set; }
        public DateTime SaleDate { get;  set; }


        public ICollection<SaleItem> Items { get; internal set; } = new List<SaleItem>();
        protected Sale() { }

        public static Sale Create(DateTime saleDate)
        {
            if (saleDate == default)
                throw new ArgumentException("Дата продажи обязательна.", nameof(saleDate));

            return new Sale { SaleDate = saleDate };
        }
        public void AddItem(int saleId, int productBatchId, int quantity, decimal price)
        {
            var item = SaleItem.Create(saleId, productBatchId, quantity, price);
            Items.Add(item);
        }
        public decimal GetTotalAmount()
        {
            return Items.Sum(item => item.GetTotal());
        }
    }
}
