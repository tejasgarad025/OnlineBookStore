using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Cart
{
    public class GetAllCartDetailsRequestBE : BaseRequestBE
    {
        public int CustomerID { get; set; }
    }
}
