using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Supplier
{
    public class GetAllSupplierResponseBE : BaseResponseBE
    {
        //SUPPLIERID,SUPPLIERNAME,SUPPLIEREMAIL,SUPPLIERPHONE,SUPPLIERADDRESS,SUPPLIERISACTIVE
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SupplierEmail { get; set; }
        public string SupplierPhoneNo { get; set; }
        public string SupplierAddress { get; set; }
        public int SupplierIsActive { get; set; }
    }
}
