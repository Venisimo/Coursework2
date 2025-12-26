using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork.ContactData
{
    public class Email
    {
        private static readonly char[] ForbiddenChars = { ' ', ',', ';', '#', '!' };

        public string Name { get; }
        public string Domain { get; }

        public Email(string email)
        {
            if (email is null)
                throw new ArgumentNullException(nameof(email));

            ValidateEmail(email);

            string[] parts = email.Split('@');
            Name = parts[0];
            Domain = parts[1];
        }

        private void ValidateEmail(string email)
        {
            // 1. Должен быть один @
            if (email.Count(c => c == '@') != 1)
                throw new ArgumentException("Email должен содержать ровно один символ '@'.");

            // 2. Проверка на запрещённые символы
            if (ForbiddenChars.Any(email.Contains))
                throw new ArgumentException("Email содержит запрещённые символы.");

            // 3. Разделение
            string[] parts = email.Split('@');

            if (string.IsNullOrWhiteSpace(parts[0]))
                throw new ArgumentException("Локальная часть (до @) не может быть пустой.");

            if (string.IsNullOrWhiteSpace(parts[1]))
                throw new ArgumentException("Доменная часть (после @) не может быть пустой.");

            // 4. Домен должен содержать точку и быть корректным
            if (!parts[1].Contains('.'))
                throw new ArgumentException("Домен должен содержать хотя бы одну точку (например, gmail.com).");

            // нельзя начинать или заканчивать точкой
            if (parts[1].StartsWith('.') || parts[1].EndsWith('.'))
                throw new ArgumentException("Домен не может начинаться или заканчиваться точкой.");

            // проверка, что части домена не пустые
            if (parts[1].Split('.').Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException("Домен содержит пустые части (например: google..com).");
        }

        public override string ToString() => $"{Name}@{Domain}";
    }
}
