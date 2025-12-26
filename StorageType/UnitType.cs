using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork.StorageType
{
    public enum UnitType
    {
        [Description("Миллиграмм")]
        Milligram,

        [Description("Миллилитров")]
        Milliliter,

        [Description("Таблеток")]
        Piece
    }
}
