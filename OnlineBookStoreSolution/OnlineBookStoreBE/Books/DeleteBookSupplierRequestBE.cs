using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Books
{
    public class DeleteBookSupplierRequestBE : BaseRequestBE
    {
        public int BookID { set; get; }
    }
}
