using System.Collections.Generic;
using System.Xml.Serialization;

namespace CourseWork.Save
{
    [XmlRoot("Medicines")]
    public class MedicineList
    {
        [XmlElement("Medicine")]
        public List<MedicineSave> Items { get; set; } = new List<MedicineSave>();
    }
}
