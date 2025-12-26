using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    //part
    public partial class Part
    {
        public Part()
        {
            UsedParts = new List<UsedPart>();
        }

        public Part(string code, int currentQuantity, string description, int minimumQuantity, string unitOfMeasure, float unitPrice) : this()
        {
            Code = code;
            CurrentQuantity = currentQuantity;
            Description = description;
            MinimunQuantity = minimumQuantity;
            UnitOfMeasure = unitOfMeasure;
            UnitPrice = unitPrice;
        }
    }
}
