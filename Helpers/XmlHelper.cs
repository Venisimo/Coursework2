using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using CourseWork;

public static class XmlHelper
{
    public static List<Manufacturer> LoadManufacturers(string path)
    {
        var doc = XDocument.Load(path);

        return doc.Root.Elements("Manufacturer")
            .Select(x => new Manufacturer(
                name: x.Element("Name")?.Value,
                amount: int.Parse(x.Element("Amount")?.Value ?? "0"),
                address: null,
                email: null,
                _TIN: null,
                _OGRN: null,
                phone: null
            ))
            .ToList();
    }
}
