using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork.ContactData
{
    public class Bank
    {
        private string name;
        private string account_number;
        private string bic;
        private Address address;
        private string account_holder_name;

        private string[] allowedTypeAcc = { "408", "407", "406" };
        private string[] codsСurrency = { "810", "978" };
        public string Name 
        { 
            get { return name; } 
            set 
            { 
                if (value == null) throw new ArgumentNullException("Название банка");
                name = value;
            } 
        }
        public string AccountNumber 
        { 
            get { return account_number; } 
            set 
            {
                if (value.Length != 20)
                {
                    throw new ArgumentException("Длина номера должна быть 20 символов");
                }
                else
                {
                    string TypeAccount = value.Substring(0, 3);
                    string CodeСurrency = value.Substring(5, 3);
                    if (!allowedTypeAcc.Contains(TypeAccount))
                    {
                        throw new ArgumentException("Неправильно указан тип счета!");
                    }
                    else if (!codsСurrency.Contains(CodeСurrency))
                    {
                        throw new ArgumentException("Неверный код валют!");
                    }
                    else account_number = value; 
                }
                 
            } 
        }
       public string BIC 
       { 
            get { return bic; } 
            set 
            {
                if (value.Length != 9)
                {
                    throw new ArgumentException("Неправильно указан БИК!");
                }
                else
                {
                    bic = value;
                }
            } 
       }


        public Address Address { get { return address; } set { address = value; } }
        public string Account_holder_name { get { return account_holder_name; } set { account_holder_name = value; } }

        public Bank(string name, string account_number, string bic, Address address, 
            string account_holder_name, string account_holder_surname, string patronymic)
        { 
            Name = name;
            AccountNumber = account_number;
            BIC = bic;
            Address = address;
            
            if (account_holder_name == null) throw new ArgumentNullException("Имя держателя");
            if (account_holder_surname == null) throw new ArgumentNullException("Фамилия держателя");
            if (account_holder_surname == null) throw new ArgumentNullException("Отчество держателя");
            
            Account_holder_name = 
                account_holder_name + " " + account_holder_surname + " " + patronymic;
        }

        public override string ToString()
        {
            return
                $"Банк: {Name}\n" +
                $"БИК: {BIC}\n" +
                $"Номер счёта: {AccountNumber}\n" +
                $"Владелец счёта: {Account_holder_name}\n" +
                $"Адрес банка: {Address}";
        }


    }
}
