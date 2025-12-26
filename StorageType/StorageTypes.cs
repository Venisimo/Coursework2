using System;
using System.Collections.Generic;

namespace CourseWork.StorageType
{
    public static class StorageTypes
    {
        public static readonly Dictionary<Type, string> StorageTypeDisplayNames = new()
        {
            { typeof(Bottle), "Флакон" },
            { typeof(Blister), "Блистер" },
            { typeof(Tube), "Тюбик" }
        };
    }
}
