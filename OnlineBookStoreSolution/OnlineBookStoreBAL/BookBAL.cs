using OnlineBookStoreBE.Books;
using OnlineBookStoreBE.Supplier;
using OnlineBookStoreDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBAL
{
    public class BookBAL
    {
        public BookDAL objBookDAL;

        public BookBAL()
        {
            objBookDAL = new BookDAL();
        }

        public InsertBookResponseBE InsertBook (InsertBookRequestBE request)
        {
            InsertBookResponseBE response = objBookDAL.InsertBook(request);
            return response;
        }

        public List<GetAllBookResponseBE> GetAllBook()
        {
            List<GetAllBookResponseBE> response = objBookDAL.GetAllBook();
            return response;
        }

        public DeleteBookSupplierResponseBE DeleteSupplierBook(DeleteBookSupplierRequestBE request)
        {
            DeleteBookSupplierResponseBE response = objBookDAL.DeleteSupplierBook(request);
            return response;
        }

        public UpdateBookSupplierResponseBE UpdateBook(UpdateBookSupplierRequestBE request)
        {
            UpdateBookSupplierResponseBE response = objBookDAL.UpdateBook(request);
            return response;
        }

        public GetBookResponseBE GetBookDetail(GetBookRequestBE request)
        {
            return objBookDAL.GetBookDetail(request);
        }
    }
}
