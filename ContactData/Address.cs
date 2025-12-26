using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork.ContactData
{
    public class Address
    {
        private string country;
        private string city;
        private string region;
        private string zipCode; 

        public string Country { get { return country; } set { country = value; } }
        public string City { get { return city; } set { city = value; } }
        public string Region { get { return region; } set { region = value; } }
        public string ZipCode { get { return zipCode; } set { zipCode = value; } }

        public Address(string country, string city, string region, string zipCode) 
        { 
            Country = country;
            City = city;
            Region = region;
            ZipCode = zipCode;
        }
        public override string ToString()
        {
            return $"{Country}, {Region}, {City}, {ZipCode}";
        }

    }
}
