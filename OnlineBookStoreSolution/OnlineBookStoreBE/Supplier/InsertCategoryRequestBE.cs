using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Supplier
{
    public class InsertCategoryRequestBE : BaseRequestBE
    {
        public string CategoryName { get; set; }
        public string CategoryDescription { get; set; }
    }
}
