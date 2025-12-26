using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace CourseWork.ContactData
{
    public class Phone
    {
        private string codeCountry;
        private string prefix;
        private string mainNumber;

        public string CodeCountry
        {
            get { return codeCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Код страны не может быть пустым!");

                if (value[0] == '+')
                {
                    string[] parts = value.Split('+');

                    if (!parts[1].All(char.IsDigit))
                        throw new ArgumentException("Код страны после + должен содержать только цифры!");
                    
                    codeCountry = value;
                }
                else 
                {
                    if (!value.All(char.IsDigit))
                        throw new ArgumentException("Код страны состит только из цифр!");
                    else
                    {
                        int number = Convert.ToInt32(value) - 1;

                        if (number < 0)
                            throw new ArgumentException("Неверный код страны!");

                        codeCountry = "+" + number;
                    }
                }
                
            }
        }
        public string Prefix 
        { 
            get { return prefix; }
            set
            {
                if (value.Length != 3)
                    throw new ArgumentException("Это поле должно содержать 2 цифры!");

                if (!value.All(char.IsDigit))
                    throw new ArgumentException("Символ должен быть цифрой!");

                prefix = value;
            }
        }

        public string MainNumber
        {
            get { return mainNumber; }
            set
            {
                if (value.Length != 7)
                    throw new ArgumentException("Это поле должно содержать 7 цифр!");

                if (!value.All(char.IsDigit))
                    throw new ArgumentException("Символ должен быть цифрой!");

                mainNumber = value;
            }
        }

        public Phone(string codeCountry, string prefix, string mainNumber)
        {
            CodeCountry = codeCountry;
            Prefix = prefix;
            MainNumber = mainNumber;
        }

        public override string ToString()
        {
            return $"{CodeCountry} ({Prefix}) {MainNumber.Substring(0, 3)}-{MainNumber.Substring(3, 2)}-{MainNumber.Substring(5, 2)}";
        }
    }
}
