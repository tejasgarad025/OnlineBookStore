using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Cart
{
    public class GetAllCartDetailsResponseBE : BaseResponseBE
    {
        public int CustomerID { get; set; }
        public int CartID {get; set; }
        public int BookID { get; set; }
        public int Quantity { get; set; }
        public string BookTitle { get; set; }
        public string BookCoverImage { get; set; }
        public int BookStock { get; set; }
        public double BookPrice { get; set; }
        public string SupplierName { get; set; }
        public double Total { get; set; }
       
    }
}
