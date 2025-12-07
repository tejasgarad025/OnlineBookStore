using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.Books
{
    public class GetBookResponseBE : BaseResponseBE
    {
        public int BookID { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public string BookDescription { get; set; }
        public double BookPrice { get; set; }
        public int BookStock { get; set; }
        public string BookCoverImage { get; set; }
        public string BookISBN { get; set; }
        public string SupplierName { get; set; }
        public string CategoryName { get; set; }
    }
}
