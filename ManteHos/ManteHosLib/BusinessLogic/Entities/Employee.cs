using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    //employee
    public partial class Employee
    {
        public Employee()
        {
            ReportedIncidents = new List<Incident>();
        }

        public Employee(string fullName, string id, string password) : this()
        {
            FullName = fullName;
            Password = password;
            Id = id;
        }
    }
}
