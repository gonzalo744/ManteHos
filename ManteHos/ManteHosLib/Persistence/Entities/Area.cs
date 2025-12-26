using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    //area
    public partial class Area
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }


        //relaciones

        [Required]
        public virtual Master Master { get; set; }

        public virtual ICollection<Incident> Incidents { get; set; }
    }
}