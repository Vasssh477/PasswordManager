using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager
{
    public class Password
    {
        public string ServiceName { get; set; }
        public string ServiceAdress { get; set; }
        public string Login { get; set; }
        public string Passwords { get; set; }
        public DateTime CreatedAt { get; set; } 

    }
}
