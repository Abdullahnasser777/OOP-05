using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace OOP_05
{
    internal abstract partial class Shipment :ITrackable
    {
        private string DescriPtion = "Unknown";
        private decimal weight = 1;
        private decimal deliveryFee = 50;
        private string trackingCode;
        private DeliveryAddress destination;

        private static int totalShipmentsCreated;
        static Shipment() 
        {
            totalShipmentsCreated = 0;
            Console.WriteLine(" Shipment System Initalized ");
        }
        public Shipment(string TrackingCode)
        {
            trackingCode = TrackingCode;
            totalShipmentsCreated++;
        }

        public Shipment(
            string TrackingCode,
            string descriPtion,
            decimal Weight,
            decimal DeliveryFee,
            DeliveryAddress Destination)
        {
            trackingCode = TrackingCode;
            DescriPtion = descriPtion;
            weight = Weight;
            deliveryFee = DeliveryFee;
            destination = Destination;
            totalShipmentsCreated++;
        }
        public static int GetTotalShipmentsCreated() => totalShipmentsCreated;
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
        }
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }


        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            Weight = newWeight + packingWeight;
        }

        public abstract void PrintShipment();
        
        public string Description
        {
            get { return DescriPtion; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }

                DescriPtion = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                {
                    return;
                }

                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value <= 0)
                {
                    return;
                }

                deliveryFee = value;
            }
        }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }

                trackingCode = value;
            }
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public abstract decimal EstimatedCost
        {
            get;
           
        }
        // Object Copying : returns The Same Reference No New Object Is Created
        public Shipment CopyShipment() 
        {
            return (Shipment)this.MemberwiseClone();
        }

        // Shallow Copy : New Shallow Object But Destination Still Points To The Same DeliveryAddress
        public Shipment ShallowCopy ()=> (Shipment)this.MemberwiseClone();

        //Deep Copy : new Shipment Object And A brand New Independent DeliveryAddress
        public Shipment DeepCopy() 
        {
            Shipment Copy = (Shipment)this.MemberwiseClone();
            Copy.Destination= this.Destination.CloneAddress();
            return Copy;
        }
        partial void OnTrackingStatusChanged(string NewStatus) 
        {
            Console.WriteLine($"Tracking Status Changed To {NewStatus}");
        }
    }
}
