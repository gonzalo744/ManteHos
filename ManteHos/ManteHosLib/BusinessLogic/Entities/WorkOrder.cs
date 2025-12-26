using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    //workOrder
    public partial class WorkOrder
    {
        public WorkOrder()
        {
            Operators = new List<Operator>();
            UsedParts = new List<UsedPart>();
        }

        public WorkOrder(DateTime startDate, Incident incident) : this()
        {
            StartDate = startDate;
            Incident = incident;
        }

        //addoperator
        public void AddOperator(Operator o) //las mayúsculas  importan
        {
            if (!Operators.Contains(o)) Operators.Add(o);
        }

        public UsedPart AddUsedPart(int quantity, Part part)
        {
            UsedPart uP= new UsedPart(quantity, part);
            UsedParts.Add(uP);
            return uP;
        }
    }
}
