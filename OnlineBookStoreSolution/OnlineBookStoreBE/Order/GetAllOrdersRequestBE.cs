using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Order
{
    public class GetAllOrdersRequestBE : BaseRequestBE
    {
        public int CustomerID { get; set; }
    }
}
