using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using CourseWork.ContactData;

namespace CourseWork
{
    public class Manufacturer : IReadData
    {
        private string name;

        private int amount;

        public string Name { get { return name; } set { name = value; } }
        public int Amount { get { return amount; } set { amount = value; } }
        public Address Address { get; set; }
        public Email Email { get; set; }
        public TIN _TIN { get; set; }
        public OGRN _OGRN { get; set; }
        public Email _Email { get; set; }
        public Phone Phone { get; set; }

        public Manufacturer(string name, int amount, Address address, Email email, TIN _TIN, OGRN _OGRN, Phone phone)
        { 
            Name = name;
            Amount = amount;
            Address = address;
            Email = email;
            this._TIN = _TIN;
            this._OGRN = _OGRN;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"{Name}";
        }
        public string ReadData()
        {
            return $"Производитель: {Name}\n" +
                   $"Количество продуктов: {Amount}\n" +
                   $"Адрес: {Address}\n" +
                   $"Email: {Email}\n" +
                   $"TIN: {_TIN}\n" +
                   $"OGRN: {_OGRN}\n" +
                   $"Телефон: {Phone}";
        }
    }

}
