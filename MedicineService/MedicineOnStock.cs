using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork
{
    public class MedicineOnStock
    {
        public Medicine Medicine { get; set; }
        private int quantity;
        private string series;
        public DateOnly IncomingDate { get; set; }
        private int reservedQuantity;
        public Contractor _Contractor { get; set; }
        private Location _Location { get; set; }
        public event Action<MedicineOnStock>? QuantityZero;

        public int Quantity
        { 
            get { return quantity; }
            set 
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("Количество не может быть меньше 0");
                }
                else if (value == 0)
                {
                    QuantityZero?.Invoke(this);
                }

                quantity = value;
            
            }
        }

        public int ReservedQuantity
        {
            get { return reservedQuantity; }
            set
            {
                ArgumentOutOfRangeException.ThrowIfNegative(value);

                reservedQuantity = value;
            }
        }

        public string Series 
        {
            get { return series; }
            set
            {
                ArgumentOutOfRangeException.ThrowIfEqual(value, null);

                series = value;
            }
        }

        public MedicineOnStock(Medicine medicine, int quantity, string series, 
            DateOnly incomingDate, int reservedQuantity,
            Contractor contractor, Location location) 
        {
            Medicine = medicine;
            Quantity = quantity;
            Series = series;
            IncomingDate = incomingDate;
            ReservedQuantity = reservedQuantity;
            _Location = location;
            _Contractor = contractor;
        }

        public override string ToString()
        {
            return
                $"Препарат: {Medicine}\n" +
                $"Серия: {Series}\n" +
                $"Количество: {Quantity}\n" +
                $"Зарезервировано: {ReservedQuantity}\n" +
                $"Доступно: {Quantity - ReservedQuantity}\n" +
                $"Дата поступления: {IncomingDate:dd.MM.yyyy}\n" +
                $"Поставщик: {_Contractor}\n" +
                $"Локация: {_Location}";
        }

    }
}
