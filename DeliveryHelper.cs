using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_05
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment is StandardShipment)
            {
                Console.WriteLine("Standard Shipment Printed Successfully.");
            }
            else if (shipment is ExpressShipment)
            {
                Console.WriteLine("Express Shipment Printed Successfully.");
            }
            else if (shipment is InternationalShipment)
            {
                Console.WriteLine("International Shipment Printed Successfully.");
            }
        }
    }
}
