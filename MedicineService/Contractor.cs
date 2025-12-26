using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CourseWork.ContactData;

namespace CourseWork
{
    public class Contractor
    {
        private string name;
        public Address _Address { get; set; }
        private Phone Phone { get; set; }
        private Bank Bank { get; set; }
        private TIN _TIN { get; set; }
        private Email Email { get; set; }

        public string Name 
        {
            get { return name; }
            set
            {
                if (value == null) throw new ArgumentNullException("Имя контрагента");

                name = value;
            }
        }
        public Contractor(string name, Address address, Phone phone,
            Bank bank, TIN tin, Email email) 
        {
            _Address = address;
            Phone = phone;
            Bank = bank;
            _TIN = tin;
            Email = email;
        }
        public override string ToString()
        {
            return
                $"Контрагент: {Name}\n" +
                $"Адрес: {_Address}\n" +
                $"Телефон: {Phone}\n" +
                $"Email: {Email}\n" +
                $"ИНН: {_TIN}\n" +
                $"Банк:\n{Bank}";
        }

    }
}
