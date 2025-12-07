using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Cart
{
    public class InsertCartRequestBE : BaseRequestBE
    {
        public int BookID { get; set; }
        public int CustomerID { get; set; }
        public int Quantity { get; set; }
    }
}
