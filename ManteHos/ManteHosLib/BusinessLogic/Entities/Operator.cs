using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    //operator
    public partial class Operator : Employee
    {
        public Operator() : base()
        {
            WorkOrders = new List<WorkOrder>();
        }

        public Operator(string fullName, string id, string password, Shift shift) : base(fullName, id, password)
        {
            Shift = shift;
            WorkOrders = new List<WorkOrder>();
        }
    }
}
