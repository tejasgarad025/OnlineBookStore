using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.AuthenticateUser
{
    public class AuthenticateUserResponseBE : BaseResponseBE
    {
        public int? UserID { get; set; }
        public string UserName { get; set; }
    }
}
