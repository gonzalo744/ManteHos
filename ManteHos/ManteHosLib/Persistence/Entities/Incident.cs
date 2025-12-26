using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class Incident
    {
        [Key]
        public int Id { get; set; }

        // Propiedades propias
        public string Department { get; set; }
        public string Description { get; set; }
        public DateTime ReportDate { get; set; }
        public Status Status { get; set; } 
        public Priority Priority {  get; set; } 
        public string RejectionReason {  get; set; }

        //relaciones
      

        [Required] //sino, no funciona
        public virtual Employee Reporter { get; set; }

        public virtual WorkOrder WorkOrder { get; set; }

        public virtual Area Area { get; set; }
    }
}