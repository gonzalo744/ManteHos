using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class Employee
    {
        [Key]
        public string Id { get; set; }

        public string FullName { get; set; }
        public string Password { get; set; }

        // Propiedades de navegación (asociaciones)
        public virtual ICollection<Incident> ReportedIncidents { get; set; }
    }
}