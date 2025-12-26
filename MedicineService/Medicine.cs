using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CourseWork.StorageType;

namespace CourseWork
{
    public class Medicine : IReadData
    {
        private string name;
        private DateOnly manufactureDate;
        private DateOnly expirationDate;
        private decimal price;
        private Category category;
        private IStorageUnit box;
        private MinHealthNumber minHealthNumber;
        private Manufacturer manufacturer;

        public string Name 
        { 
            get { return name; } 
            set 
            { 
                if (value == null) throw new ArgumentNullException("Навзание лекарства");
                name = value; 
            } 
        
        }
        public DateOnly ManufactureDate { get { return manufactureDate; } set { manufactureDate = value; } }
        public DateOnly ExpirationDate { get { return expirationDate; } set { expirationDate = value; } }
        public decimal Price { get { return price; } set { price = value; } }
        public Category _Category { get { return category; } set { category = value; } }
        public IStorageUnit Box { get { return box; } set { box = value; } }
        public MinHealthNumber MinHealthNumber { get; set; } 
        public Manufacturer Manufacturer { get { return manufacturer; } set { manufacturer = value; } } 

        public Medicine(string name, DateOnly manufactureDate, DateOnly expirationDate, decimal price, 
            Category category, IStorageUnit box, MinHealthNumber minHealthNumber, Manufacturer manufacturer) 
        {
            Name = name;
            ManufactureDate = manufactureDate;
            ExpirationDate = expirationDate;
            Price = price;
            _Category = category;
            Box = box;
            Manufacturer = manufacturer;
            MinHealthNumber = minHealthNumber;
        }

        public Medicine() { }
        public override string ToString()
        {
            return $"Название: {Name}\n" +
                   $"Производство: {ManufactureDate}, Срок годности: {ExpirationDate}\n" +
                   $"Номер Минздрава: {MinHealthNumber}\n" +
                   $"Цена: {Price} руб., Категория: {_Category}\n" +
                   $"Упаковка: {Box?.Quantity} {Box?.Unit}\n" +
                   $"Производитель:\n{Manufacturer}";
        }

        public string ReadData()
        {
            return $"{Name} {ManufactureDate} {ExpirationDate} {minHealthNumber} {Price} {_Category} {Box} {Box.Quantity} {Box.Unit}";
        }
    }
}
