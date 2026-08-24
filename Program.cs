namespace OOP_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01
            #region Question 01 Object Copying
            //​a) When you assign shipment2 = shipment1, you are not copying the object itself—you are only copying its reference(memory address). Both variables now point to the exact same location in memory.
            //b) No, a new object is not created. Any modification made through shipment2 will immediately reflect in shipment1 because they share the same instance.
            //​c) Copying the object: Creates a genuine new instance in memory. Copying the reference: Simply duplicates the memory address pointing to the existing object.
            #endregion

            #region Question 02 Shallow Copy Vs Deep Copy
            //​a) Shallow Copy: Creates a new object instance, but any reference-type fields inside it still point to the original reference objects.
            //​b) Deep Copy: Creates a new object instance along with brand-new copies of all reference-type fields nested within it.
            //​c) In Shallow Copy: Reference fields (such as DeliveryAddress when defined as a class) remain shared between the original and copied object.
            //​d) In Deep Copy: Every reference field is cloned into an entirely independent copy.
            //​e) Example: If you need to update the delivery address on a copied Shipment without modifying the original shipment's address, you must perform a Deep Copy.
            #endregion

            #region Question 02 Absraction Classes Vs InterFaces
            ///A)Difference: Absract Class Defines An is a RelationShp (Can Store Data And Method Code) InterFaces Defines A Can Do Contrect (Defines Behavior Only)
            ///
            ///B)When To Use InterFace: To Give Shared D  Behaviors To Unrelated classes Or To Allow Multiple 
            ///
            ///C)Multiple Inheritance 
            ///Multiple abstract Classes ? No
            ///Multiple InterFaces ? Yes
            #endregion

            #region Question 03 Static Members
            //​a) Static field vs. Instance field: A static field maintains a single shared value across all class instances. An instance field gives every object its own independent copy.
            //​b) Static method: Called directly on the class (ClassName.Method()) without instantiating an object. It cannot directly access instance members because it is not bound to a specific object.
            //​c) Static constructor: Executes automatically exactly once—when the class is first accessed or its first instance is created. It cannot be invoked manually.
            //​d) Static class: A class containing only static members that cannot be instantiated.

            #endregion

            #region Question 04 Extensiob Methods
            //​a) A technique to add new methods to an existing type without modifying its source code or deriving a child class.
            //​b) The first parameter of the method must include the this modifier.
            //​c) Must be declared inside a static class.
            //​d) No, extension methods are not actual members of the target class, meaning they cannot access its private or protected members.
            #endregion

            #region Question 05 Partial Classes & Methods
            //​a) Partial class: A single class definition split across multiple .cs files, which the compiler merges into one complete class at build time.
            //​b) Purpose: Helps organize large codebases and cleanly separate responsibilities (e.g., separating auto-generated code from manual logic).
            //​c) Partial method: A method declared in one part of a partial class whose optional implementation can be provided in another part.
            //​d) Missing Implementation: If no implementation is provided for a partial method, the compiler completely removes the signature and all calls to it from the compiled assembly.
            #endregion
            #endregion


            #region Part 02
            #region Delivery Center

            DeliveryCenter center = new DeliveryCenter();

            Console.ForegroundColor = ConsoleColor.DarkGreen;

            Console.WriteLine("====================================");
            DeliveryUtilities.PrintSystemTitle(center.CenterName = Check.ReadNonEmptyString("Enter Delivery Center Name : "));
            //Console.WriteLine("====================================");

            #endregion

            #region Create Driver 
            //======================================================
            //Create Driver
            //======================================================
            Console.Clear();
            DeliveryUtilities.PrintSystemTitle($"Center Name :{center.CenterName}");
            DeliveryUtilities.PrintSystemTitle("Create Driver");
            int driverId = Check.ReadPositveInt("Enter Driver ID :");
            string fullName = Check.ReadNonEmptyString("Enter Driver full Name :");
            int phoneNumber = Check.ReadPositveInt("Enter Driver Phone Number :");
            Driver driver = new Driver(driverId, fullName, phoneNumber);
            center.Driver = driver;
            #endregion

            #region Create Shipments
            Console.Clear();
            Console.WriteLine();
            // Array contains the shipment types required by Assignment 05
            string[] shipmentTypes = { "Standard", "Express", "International" };


            // Array required to store the created shipments
            Shipment[] shipments = new Shipment[shipmentTypes.Length];

            for (int i = 0; i < shipmentTypes.Length; i++)
            {
                Console.Clear();
                DeliveryUtilities.PrintSystemTitle("Creating Shipment");
                Console.ForegroundColor =
                ConsoleColor.DarkMagenta;

                Console.WriteLine();
                DeliveryUtilities.PrintSystemTitle($"*** Enter {shipmentTypes[i]} Shipment Data ***");

                // Common Data
                string trackingCode = Check.ReadNonEmptyString("Tracking Code :");

                string description = Check.ReadNonEmptyString("Description :");

                decimal weight = Check.ReadPositiveDecimal("Weight :");

                decimal deliveryFee = Check.ReadPositiveDecimal("Delivery Fee :");

                string city1 = Check.ReadNonEmptyString("City:");

                string street1 = Check.ReadNonEmptyString("Street:");

                int buildingNumber1 = Check.ReadPositveInt("Building Number:");


                Shipment shipment = null!;


                // Switch chooses the Shipment type
                switch (shipmentTypes[i])
                {

                    case "Standard":
                        shipment = new StandardShipment(trackingCode, description, weight, deliveryFee, new DeliveryAddress(city1, street1, buildingNumber1));
                        DeliveryUtilities.PrintSystemTitle("Standard Shipment Created");
                        break;

                    case "Express":
                        decimal extraFee = Check.ReadPositiveDecimal("Extra Fee :");
                        shipment = new ExpressShipment(trackingCode, description, weight, deliveryFee, new DeliveryAddress(city1, street1, buildingNumber1), extraFee);
                        DeliveryUtilities.PrintSystemTitle("Express Shipment Created");
                        break;

                    case "International":
                        string country = Check.ReadNonEmptyString("Destination Country :");
                        decimal customsFee = Check.ReadPositiveDecimal("Customs Fee :");
                        shipment = new InternationalShipment(trackingCode, description, weight, deliveryFee, new DeliveryAddress(city1, street1, buildingNumber1), country, customsFee);
                        DeliveryUtilities.PrintSystemTitle("International Shipment Created");
                        break;
                }
                string initialStatus = shipmentTypes[i] switch
                {
                    "Standard" => "In Transit",
                    "Express" => "Out For Delivery",
                    "International" => "Delivered",
                    _ => "Pending"
                };
                shipment.UpdateTrackingStatus(initialStatus);
                Console.Clear();


                // Store shipment in the Array
                shipments[i] = shipment!;
                // Add shipment to Delivery Center
                if (center.AddShipment(shipment!))
                {
                    DeliveryUtilities.PrintSystemTitle("Shipment Added Successfully.");
                }
                else
                {
                    DeliveryUtilities.PrintSystemTitle("Failed To Add Shipment.");
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Totel Shipment Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.Clear();
            #endregion

            #region Search Shipment
            Console.Clear();

            Console.WriteLine();

            Console.Write("Please Enter Tracking Code To Search :");

            string searchCode = Console.ReadLine()!;

            Shipment foundShipment = center[searchCode]!;

            if (foundShipment != null)
            {
                DeliveryUtilities.PrintSystemTitle("Shipment Found Successfully.");

                foundShipment.PrintShipment();
            }
            else
            {

                DeliveryUtilities.PrintSystemTitle("Shipment Not Found.");
            }

            #endregion

            #region Remove Shipment

            Console.WriteLine();

            Console.Write("Please Enter Tracking Code To Remove :");

            string removeCode = Console.ReadLine()!;


            if (center.RemoveShipment(removeCode))
            {

                DeliveryUtilities.PrintSystemTitle("Shipment Remove Successfully.");
                for (int j = 0; j < shipments.Length; j++) 
                if (shipments[j] != null && shipments[j].TrackingCode == removeCode)
                {
                    shipments[j] = null!;
                }
            }
            else
            {
                DeliveryUtilities.PrintSystemTitle("Shipment Not Found.");
            }

            #endregion

            #region Remaining Shipments

            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("====================================");
            center.PrintAllShipments();


            #endregion

            #region Print All Shipments
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("====================================");
            Console.WriteLine($"Center Name : {center.CenterName}");
            Console.WriteLine($"Driver ID : {center.Driver.DriverId}");
            Console.WriteLine($"Driver FullName : {center.Driver.FullName}");
            Console.WriteLine($"Driver Phone : {center.Driver.PhoneNumber}");
            Console.WriteLine("====================================");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkRed;
            //Console.WriteLine("====================================");
            DeliveryUtilities.PrintSystemTitle("Delivery Center");
            //Console.WriteLine("====================================");
            center.PrintAllShipments();

            #endregion

            #region Tracking Status
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine();

            //Console.WriteLine("====================================");

            DeliveryUtilities.PrintSystemTitle("Tracking Status");

            //Console.WriteLine("====================================");


            // Required by Assignment 05
            center.PrintTrackingStatuses();

            #endregion

            #region Delivery Report
            Console.ForegroundColor = ConsoleColor.Green;
            DeliveryReport report = new DeliveryReport();

            Console.WriteLine();
            //Console.WriteLine("====================================");
            DeliveryUtilities.PrintSystemTitle("Insurance");
            //Console.WriteLine("====================================");
            center.PrintAllInsurance(report);
            Console.ForegroundColor = ConsoleColor.White;
            DeliveryUtilities.PrintSystemTitle("Smart Delivery Mangement System");

            Console.WriteLine();
            Console.WriteLine("Shipment System Initialized");
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            int remainingCount = 0;
            for (int i = 0; i < shipmentTypes.Length; i++)
            {
                if (shipmentTypes[i] != null)
                {
                    Console.WriteLine($"{shipmentTypes[i]}Shipment Created");
                    remainingCount++;
                }
                else
                {
                    Console.WriteLine($"{shipmentTypes[i]}Shipment Removed");
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Totel Shipment Created : {Shipment.GetTotalShipmentsCreated()}");
            //Console.WriteLine("Standard Shipment Created");
            //Console.WriteLine("Express Shipment Created");
            //Console.WriteLine("International Shipment Created");

            #endregion

            #region Object Copying  
            Console.ForegroundColor = ConsoleColor.White;
            DeliveryUtilities.PrintSystemTitle("Object Copying");

            if (shipments[0] == null)
            {
                Console.WriteLine("Shipment Wes Removed . Skipping Object Copying Demo");
            }
            else
            {

                Shipment OriginalShipment = shipments[0];
                Shipment AssignedShipment = OriginalShipment;

                Console.WriteLine($"Original Shipment : {OriginalShipment.TrackingCode}");
                Console.WriteLine($"Assigned Shipment : {AssignedShipment.TrackingCode}");
                Console.WriteLine($"Same Object : {ReferenceEquals(OriginalShipment, AssignedShipment)}");

                string originalCity =OriginalShipment.Destination.City; 
                Console.WriteLine();
                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Shallow Copy");
                DeliveryUtilities.PrintSeparator();

                Shipment CopiedShipment = OriginalShipment.ShallowCopy();
                Console.WriteLine($"Original Shipment Address : {OriginalShipment.Destination.City}");
                Console.WriteLine($"Copied Shipment Address   : {CopiedShipment.Destination.City}");
                Console.WriteLine($"Same Object : {ReferenceEquals(OriginalShipment, CopiedShipment)}");

                Console.WriteLine();
                Console.WriteLine("Changing copied shipment address…");
                CopiedShipment.Destination.City = (center.CenterName);
                Console.WriteLine();

                Console.WriteLine($"Original Shipment Address : {OriginalShipment.Destination.City}");
                Console.WriteLine($"Copied Shipment Address   : {CopiedShipment.Destination.City}");
                Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(OriginalShipment.Destination, CopiedShipment.Destination)}");
                OriginalShipment.Destination.City = originalCity;
                Console.WriteLine();
                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Deep Copy");
                DeliveryUtilities.PrintSeparator();

                if (shipments[0] == null)
                {
                    Console.WriteLine("Shipment Wes Removed . Skipping Deep Copy Demo.");
                }
                else
                {
                    Shipment deepCopyShipment = shipments[0].DeepCopy();
                    Console.WriteLine($"Original Shipment Address : {shipments[0].Destination.City}");
                    Console.WriteLine($"Copied Shipment Address   : {deepCopyShipment.Destination.City}");

                    Console.WriteLine();
                    Console.WriteLine("Changing copied shipment address…");
                    deepCopyShipment.Destination.City = (center.CenterName);
                    Console.WriteLine();

                    Console.WriteLine($"Original Shipment Address : {shipments[0].Destination.City}");
                    Console.WriteLine($"Copied Shipment Address   : {deepCopyShipment.Destination.City}");
                    Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipments[0].Destination, deepCopyShipment.Destination)}");
                }
            }
            #endregion

            #region Extension Methods
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Extension Methods");

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine(shipments[i].GetSummary());
                }
            }

            Console.WriteLine();
            if (shipments[0] != null) 
            {
            Console.WriteLine($"{shipments[0].TrackingCode} Is Deliverad : {shipments[0].IsDelivered()}");
            }
            if (shipments[2] != null)
            {
                Console.WriteLine($"{shipments[2].TrackingCode} Is Deliverad : {shipments[2].IsDelivered()}");
            }
            #endregion

            #region Tracking Status Update (Partial Method)
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            if (shipments[0] != null) 
            {
            shipments[0].UpdateTrackingStatus("Out For Delivery");
            }
            else
            Console.WriteLine("Shipment Wes Removed . Skipping Status Update");
                
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Static Utilitis");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Delivery Center");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine($"Total Shipment Created : {Shipment.GetTotalShipmentsCreated()}");

            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Partial Method");
            if (shipments[0] != null)

            shipments[0].UpdateTrackingStatus("Delivered");

            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
            #endregion
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.ReadKey();
            #endregion
        }

    }
}
