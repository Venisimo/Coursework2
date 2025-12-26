using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork.StorageType
{
    public class Bottle : IStorageUnit
    {
        public int Quantity { get; set; }
        public UnitType Unit { get; set; }

        public Bottle(int quantity, UnitType unit)
        {
            Quantity = quantity;
            Unit = unit;
        }
    }
}
