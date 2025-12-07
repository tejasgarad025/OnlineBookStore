using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Customer
{
    public class GetAllCustomerResponseBE : BaseResponseBE
    {
        //CUSTOMERID,CUSTOMERNAME,CUSTOMEREMAIL,CUSTOMERPHONE,CUSTOMERADDRESS,CUSTOMERISACTIVE
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhoneNo { get; set; }
        public string CustomerAddress { get; set; }
        public int CustomerIsActive { get; set; }
    }
}
