using OnlineBookStoreBE.AuthenticateUser;
using OnlineBookStoreDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBAL
{
    public class AuthenticateUserBAL
    {
        public AuthenticateUserDAL objDAL;

        public AuthenticateUserBAL()
        {
            objDAL = new AuthenticateUserDAL();
        }

        public AuthenticateUserResponseBE AuthenticateUser(AuthenticateUserRequestBE request)
        {
            AuthenticateUserResponseBE response = objDAL.AuthenticateUser(request);
            return response;
        }

        public AuthenticateAdminResponseBE AuthenticateAdmin(AuthenticateAdminRequestBE request)
        {
            return objDAL.AuthenticateAdmin(request);
        }

        public ActivateUserResponseBE ActivateUser(ActivateUserRequestBE request)
        {
            return objDAL.ActivateUser(request);
        }
    }
}
