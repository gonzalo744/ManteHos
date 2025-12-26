using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    //usedPart
    public partial class UsedPart
    {
        public UsedPart()
        {
            // No tiene colecciones
        }

        public UsedPart(int quantity, Part part) : this()
        {
            Quantity = quantity;
            Part = part;

            //si leo el código de los tests puedo intuir el código que necesito
            if (quantity <= part.CurrentQuantity - part.MinimunQuantity)
            {
                Needed = false;
                part.CurrentQuantity -= quantity;
            }
            else
            {
                Needed = true;
            }
        }
    }
}
