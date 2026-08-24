using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_05
{
    internal class DeliveryAddress
    {
        public string City = "Unknown";
        public string Street = "Unknown";
        public int BuildingNumber = 0;

        public DeliveryAddress() { }
        public DeliveryAddress(
            string city,
            string street,
            int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress() => $"{City},{Street},  {BuildingNumber}";
        
        public DeliveryAddress CloneAddress()=>new DeliveryAddress(City, Street, BuildingNumber);   
    }
}
