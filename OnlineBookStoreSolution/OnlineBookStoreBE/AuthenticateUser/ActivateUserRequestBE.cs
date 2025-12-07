using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBE.AuthenticateUser
{
    public class ActivateUserRequestBE : BaseRequestBE
    {
        public int UserID { get; set; }
        public int Activation { get; set; }
        public string UserRole {get; set; }
    }
}
