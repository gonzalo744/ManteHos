using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class WorkOrder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; } // Nullable - no necesita [Required]

        public string RepairReport { get; set; }


        // Relaciones
        [Required]
        public virtual Incident Incident { get; set; }


        public virtual ICollection<Operator> Operators { get; set; }

        public virtual ICollection<UsedPart> UsedParts { get; set; }
    }
}
