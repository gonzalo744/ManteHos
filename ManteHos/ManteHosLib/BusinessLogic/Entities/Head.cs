using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    //head
    public partial class Head : Employee
    {
        public Head() : base()
        {
            ManagedAreas = new List<Area>();
        }

        public Head(string fullName, string id, string password) : base(fullName, id, password)
        {
            ManagedAreas = new List<Area>();
        }

    }
}
