using System;
using System.IO;
using System.Xml.Serialization;

namespace CourseWork.Save
{
    public static class Serializer
    {
        public static void SaveMedicineToXml(Medicine medicine, string filePath)
        {
            MedicineList medicineList;

            if (File.Exists(filePath))
            {
                var serializer = new XmlSerializer(typeof(MedicineList));
                using (var reader = new StreamReader(filePath))
                {
                    medicineList = (MedicineList)serializer.Deserialize(reader)!;
                }
            }
            else
            {
                medicineList = new MedicineList();
            }

            medicineList.Items.Add(new MedicineSave(medicine));

            var serializerSave = new XmlSerializer(typeof(MedicineList));
            using (var writer = new StreamWriter(filePath))
            {
                serializerSave.Serialize(writer, medicineList);
            }

            Console.WriteLine($"Данные успешно сохранены в файл: {Path.GetFullPath(filePath)}");
        }
        public static MedicineList LoadMedicinesFromXml(string filePath)
        {
            if (!File.Exists(filePath))
                return new MedicineList();

            var serializer = new XmlSerializer(typeof(MedicineList));
            using (var reader = new StreamReader(filePath))
            {
                return (MedicineList)serializer.Deserialize(reader)!;
            }
        }

    }
}
