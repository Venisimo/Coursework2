namespace CourseWork.StorageType
{
    public class Blister : IStorageUnit
    {
        public int Quantity { get; set; }
        public UnitType Unit { get; set; }

        public Blister(int quantity, UnitType unit)
        { 
            Quantity = quantity;
            Unit = unit;
        }
    }
}
