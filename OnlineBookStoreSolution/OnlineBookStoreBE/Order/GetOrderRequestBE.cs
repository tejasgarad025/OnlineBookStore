using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Order
{
    public class GetOrderRequestBE : BaseRequestBE
    {
        public int OrderID { get; set; }
    }
}
