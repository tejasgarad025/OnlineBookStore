using OnlineBookStoreBE.Customer;
using OnlineBookStoreDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OnlineBookStoreBAL
{
    public class CustomerBAL
    {
        public CustomerDAL objCustomerDal;

        public CustomerBAL()
        {
            objCustomerDal = new CustomerDAL();
        }

        public InsertCustomerResponseBE InsertCustomer (InsertCustomerRequestBE request)
        {
            InsertCustomerResponseBE response = objCustomerDal.InsertCustomer(request);
            return response;
        }

        public List<GetAllCustomerResponseBE> GetAllCustomer()
        {
            return objCustomerDal.GetAllCustomer();
        }
    }
}
