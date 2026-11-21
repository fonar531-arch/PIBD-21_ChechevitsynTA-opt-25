using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otp_lab_25
{

    public interface ISaleItemRepository
    {
        IReadOnlyList<SaleItem> GetAll();
        IReadOnlyList<SaleItem> GetBySaleId(int saleId);
        SaleItem GetById(int id);
        void Add(SaleItem item);
        void Delete(int id);
    }
}

