using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork.ContactData
{
    public class OGRN
    {
        public string Value { get; }

        public string Year { get; }
        public string CodeRegion { get; }
        public string InspectionTax { get; }
        public string OrderNumber { get; }
        public string ControlNumber { get; }

        public OGRN(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException(nameof(value), "ОГРН не может быть пустым.");

            value = value.Trim();

            // ОГРН юридических лиц — 13 цифр
            if (value.Length != 13)
                throw new ArgumentException("ОГРН должен содержать ровно 13 цифр.");

            if (!value.All(char.IsDigit))
                throw new ArgumentException("ОГРН должен содержать только цифры.");

            Value = value;

            Year = value.Substring(0, 2);
            CodeRegion = value.Substring(2, 2);
            InspectionTax = value.Substring(4, 2);
            OrderNumber = value.Substring(6, 5);
            ControlNumber = value.Substring(11, 2);
        }

        public override string ToString() => Value;
    }
}
