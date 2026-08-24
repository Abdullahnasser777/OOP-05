namespace OOP_05
{
    internal class DeliveryCenter
    {
        private string centerName;
        private Shipment[] shipments;
        private Driver driver;

        public string CenterName
        {
            get { return centerName; }
            set { centerName = value; }
        }

        public Driver Driver
        {
            get { return driver; }
            set { driver = value; }
        }

        public DeliveryCenter(int size = 20)
        {
            if (size > 0 && size <= 20)
            {
                shipments = new Shipment[size];
            }
            else
            {
                shipments = new Shipment[20];
            }
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }

                return null;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value!;
                }
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null!;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                    Console.WriteLine();
                }
            }
        }
        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
        public void  PrintAllInsurance (DeliveryReport report) 
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is IInsurable insurable)
                {
                    report.PrintInsurance(insurable);
                }
            }
        }
    }
}
