using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineBookStoreDAL;
using OnlineBookStoreBE.Supplier;

namespace OnlineBookStoreBAL
{
    public class SupplierBAL
    {
        public SupplierDAL objSupplierDAl;

        public SupplierBAL()
        {
            objSupplierDAl = new SupplierDAL();
        }

        public InsertSupplierResponseBE InsertSupplier (InsertSupplierRequestBE request)
        {
            InsertSupplierResponseBE response = objSupplierDAl.InsertSupplier(request);
            return response;
        }

        public List<GetAllSupplierBookResponseBE> GetAllSupplierBook(GetAllSupplierBookRequestBE request)
        {
            List<GetAllSupplierBookResponseBE> response = objSupplierDAl.GetAllSupplierBook(request);
            return response;
        }


        public List<GetAllSupplierResponseBE> GetAllSupplier()
        {
            List<GetAllSupplierResponseBE> response = objSupplierDAl.GetAllSupplier();
            return response;
        }
    }
}
