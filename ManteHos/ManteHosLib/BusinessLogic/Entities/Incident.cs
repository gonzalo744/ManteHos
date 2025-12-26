using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    //incident
    public partial class Incident
    {
        public Incident()
        {
            //UsedParts = new List<UsedPart>();
        }

        public Incident(string department, string description, DateTime reportDate, Employee reporter) : this()
        {
            Department = department;
            Description = description;
            ReportDate = reportDate;
            Reporter = reporter;
            Status = Status.Created;
        }
    }
}
