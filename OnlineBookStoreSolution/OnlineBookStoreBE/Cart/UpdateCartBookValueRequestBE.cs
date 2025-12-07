using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Cart
{
    public class UpdateCartBookValueRequestBE : BaseRequestBE
    {
        public int CartID { get; set; }
        public int Quantity { get; set; }
    }
}
