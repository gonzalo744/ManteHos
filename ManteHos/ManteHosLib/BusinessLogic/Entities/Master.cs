using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    //master
    public partial class Master : Employee
    {
        public Master()
        {
        }

        public Master(string fullName, string id, string password) : base(fullName, id, password)
        {
          
        }
    }
}
