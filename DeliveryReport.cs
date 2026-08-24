using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_05    
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment) 
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }
        public void PrintInsurance(IInsurable shipment) 
        {
            string shipmentName = shipment.GetType().Name.Replace("Shipment ", " Shipment ");

            Console.WriteLine($" {shipmentName} Insurance : {shipment.CalcuateInsurance():0.00}EGP");
        }
    }
}
