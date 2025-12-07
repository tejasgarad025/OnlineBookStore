using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Order
{
    public class GetAllorderStatusResponseBE : BaseResponseBE
    {
        public int OrderID { get; set; }
        public string OrderDate { get; set; }
        public string BookTitle { get; set; }
        public double BookPrice { get; set; }
        public int Quantity { get; set; }
        public double Total { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerAddress { get; set; }        
        public string SupplierName { get; set; }
        public string OrderStatus { get; set; }
    }
}
