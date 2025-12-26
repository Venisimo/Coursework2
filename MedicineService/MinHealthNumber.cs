using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CourseWork
{
    public class MinHealthNumber
    {
        public string Abbreviation { get; }
        public string CodeCountry { get; }
        public string CodeStatus { get; }
        public string OrderNumber { get; }

        // Конструктор принимает одну строку регистрационного номера
        public MinHealthNumber(string fullNumber)
        {
            if (string.IsNullOrWhiteSpace(fullNumber))
                throw new ArgumentNullException(nameof(fullNumber), "Регистрационный номер не может быть пустым.");

            fullNumber = fullNumber.Trim();

            // Пример формата: "ЛП-009084-РГ-RU"
            // Регулярка для извлечения частей: Аббревиатура, Номер, Код статуса, Код страны
            var match = Regex.Match(fullNumber, @"^([А-ЯЁ]{2})-(\d{6})-([А-ЯЁ]{2})-([A-Z]{2})$");

            if (!match.Success)
                throw new ArgumentException("Регистрационный номер имеет неверный формат. Ожидается: АБ-123456-СТ-CC");

            Abbreviation = match.Groups[1].Value;
            OrderNumber = match.Groups[2].Value;
            CodeStatus = match.Groups[3].Value;
            CodeCountry = match.Groups[4].Value;
        }

        public override string ToString()
        {
            return $"{Abbreviation}-{OrderNumber}-{CodeStatus}-{CodeCountry}";
        }
    }

}
