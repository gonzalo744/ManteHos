using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public enum Status : int
    {
        Created,
        Accepted,
        Rejected,
        InProgress,
        Completed,
        Pending 
    }
}
