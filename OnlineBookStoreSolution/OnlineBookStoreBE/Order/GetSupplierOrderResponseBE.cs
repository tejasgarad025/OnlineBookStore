using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Order
{
    public class GetSupplierOrderResponseBE : BaseResponseBE
    {
        //O.ORDERID,O.ORDERDATE,B.BOOKTITLE,B.BOOKPRICE,P.QUANTITY,O.TOTAL,C.CUSTOMERNAME,C.CUSTOMERPHONE,C.CUSTOMERADDRESS,O.ORDERSTATUS
        public int OrderID { get; set; }
        public string OrderDate { get; set; }
        public string BookTitle { get; set; }
        public double BookPrice { get; set; }
        public int Quantity { get; set; }
        public double Total { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerAddress { get; set; }
        public string OrderStatus { get; set; }
        public int BookID { get; set; }
    }
}
