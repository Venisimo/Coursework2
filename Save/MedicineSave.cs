using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CourseWork.StorageType;

namespace CourseWork.Save
{
    public class MedicineSave
    {
        public string Name { get; set; }
        public string ManufactureDate { get; set; } // DateOnly как string
        public string ExpirationDate { get; set; }
        public string MinHealthNumber { get; set; }
        public decimal Price { get; set; }
        public Category Category { get; set; }
        public int StorageQuantity { get; set; }
        public UnitType StorageUnit { get; set; }
        public string StorageTypeName { get; set; }
        public string ManufacturerName { get; set; }

        public MedicineSave() { }

        public MedicineSave(Medicine medicine)
        {
            Name = medicine.Name;
            ManufactureDate = medicine.ManufactureDate.ToString("yyyy-MM-dd");
            ExpirationDate = medicine.ExpirationDate.ToString("yyyy-MM-dd");
            MinHealthNumber = medicine.MinHealthNumber.ToString();
            Price = medicine.Price;
            Category = medicine._Category;
            StorageQuantity = medicine.Box.Quantity;
            StorageUnit = medicine.Box.Unit;
            ManufacturerName = medicine.Manufacturer.ToString();
        }
    }

}
