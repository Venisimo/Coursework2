using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork.StorageType
{
    public class Tube : IStorageUnit
    {
        public int Quantity { get; }
        public UnitType Unit { get; }

        public Tube(int quantity, UnitType unit)
        {
            Quantity = quantity;
            Unit = unit;
        }
    }
}
