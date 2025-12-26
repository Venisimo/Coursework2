using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork.ContactData
{
    public class TIN
    {
        public string Value { get; }

        public string RegionCode { get; }
        public string TaxOfficeCode { get; }
        public string OrderNumber { get; }
        public char ControlDigit { get; }

        public TIN(string value)
        {
            if (value is null)
                throw new ArgumentNullException(nameof(value));

            // Убираем пробелы, если пользователь случайно добавил
            value = value.Trim();

            // ИНН РФ — 10 или 12 цифр (10 — юр. лица, 12 — физ. лица)
            if (value.Length != 10 && value.Length != 12)
                throw new ArgumentException("ИНН должен содержать 10 или 12 цифр.");

            // Проверка что все символы — цифры
            if (!value.All(char.IsDigit))
                throw new ArgumentException("ИНН должен содержать только цифры.");

            // --- Сохраняем полное значение ---
            Value = value;

            // Разбиваем на логические части (это не строго регламентировано, но принято)
            RegionCode = value.Substring(0, 2);
            TaxOfficeCode = value.Substring(2, 2);

            if (value.Length == 10)
            {
                // Юр. лица
                OrderNumber = value.Substring(4, 5);
                ControlDigit = value[9];
            }
            else
            {
                // Физ. лица
                OrderNumber = value.Substring(4, 7);
                ControlDigit = value[11];
            }
        }

        public override string ToString() => Value;
    }
}
