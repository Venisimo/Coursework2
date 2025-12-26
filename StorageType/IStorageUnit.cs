using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork.StorageType
{
    public interface IStorageUnit
    {
        public int Quantity { get; }
        public UnitType Unit { get; }
    }
}
