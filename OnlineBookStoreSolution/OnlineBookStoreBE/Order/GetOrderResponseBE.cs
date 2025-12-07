using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Order
{
    public class GetOrderResponseBE : BaseResponseBE
    {
        public int OrderID { get; set; }
        public double Total { get; set; }
    }
}
