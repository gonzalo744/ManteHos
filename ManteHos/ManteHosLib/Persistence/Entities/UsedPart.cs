using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class UsedPart
    {
        [Key]
        public int Id { get; set; }

        public int Quantity { get; set; }
        public bool Needed { get; set; }


        // relaciones
        public string PartCode { get; set; }

        [Required]
        public virtual Part Part { get; set; }

        //public int WorkOrderId { get; set; }
        //public virtual WorkOrder WorkOrder { get; set; }
    }
}
