using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Order
{
    public class UpdateOrderStatusRequestBE : BaseRequestBE
    {
        public int OrderID { get; set; }
        public int BookID { get; set; }
        public string OrderStatus { get; set; }
    }
}
