using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class Head : Employee
    {
        public string Department { get; set; }
       

       
       // public virtual Master Master { get; set; }

        public virtual ICollection<Area> ManagedAreas { get; set; }
    }
}
