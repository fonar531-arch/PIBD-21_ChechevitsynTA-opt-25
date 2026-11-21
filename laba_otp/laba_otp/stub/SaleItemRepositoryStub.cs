using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;


namespace otp_lab_25
{
    public class SaleItemRepositoryStub : ISaleItemRepository
    {
        public IReadOnlyList<SaleItem> GetAll()
        {
            return Array.Empty<SaleItem>();
        }

        public IReadOnlyList<SaleItem> GetBySaleId(int saleId)
        {
            return Array.Empty<SaleItem>();
        }

        public SaleItem GetById(int id)
        {
            return null;
        }

        public void Add(SaleItem item) { }
        public void Delete(int id) { }
    }

}
