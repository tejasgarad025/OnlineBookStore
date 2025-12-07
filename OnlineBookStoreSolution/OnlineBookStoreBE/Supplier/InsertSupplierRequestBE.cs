using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Supplier
{
    public class InsertSupplierRequestBE : BaseRequestBE
    {
        public string SupplierName { get; set; }
        public string SupplierEmail { get; set; }
        public string SupplierPhone { get; set; }
        public string SupplierPassword { get; set; }
        public string SupplierAddress { get; set; }
    }
}
