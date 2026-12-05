using System.Runtime.InteropServices;

namespace AssOOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1 
            // a) hen we cretae a copy from a struct , It creates a new copy of the struct and any changes made to the copy do not affect the original struct.
            // b) when we craete a copy from a class, It creates a reference to that class and any changed made to the copy affects the original class.
            #endregion


            #region Question 2 
            // a) no Control over modification: that any method or derived class can change the value of the field.
            // No protection of internal state: The class cannot control how its data is accessed or modified.
            // Invalid data can enter the object: The description can be null, empty, or whitespace.

            //b) Private fields prevent direct access to the internal data. Public properties provide controlled access and allow validation before changing the values.
            #endregion
            // a) Create DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();

            // b) Enter data for three shipments
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("\nEnter Shipment " + (i + 1) + " Data");

                Console.Write("TrackingCode: ");
                string trackingCode = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("DeliveryFee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("State: ");
                string state = Console.ReadLine();

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine());

                // Create DeliveryAddress
                DeliveryAddress address = new DeliveryAddress(
                    street,
                    city,
                    state,
                    buildingNumber
                );

                // c) Create Shipment and add it
                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Delivery Center is full.");
                }
            }

            // d) Print shipments using integer indexer
            Console.WriteLine("\n---All Shipments---");

            for (int i = 0; i < 3; i++)
            {
                if (center[i] != null)
                {
                    center[i].PrintShipmentDetails();
                    Console.WriteLine();
                }
            }

            // e) Ask for tracking code
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            // f) Search using string indexer
            Shipment foundShipment = center[searchCode];

            // g) Print result
            if (foundShipment != null)
            {
                Console.WriteLine(
                    "Shipment found: " +
                    foundShipment.getTrackingCode() + " - " +
                    foundShipment.description
                );
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // h) Demonstrate struct copy behavior
            Console.WriteLine("\n---Struct Copy Test---");

            DeliveryAddress originalAddress =
                new DeliveryAddress(
                    "Tahrir Street",
                    "Cairo",
                    "Egypt",
                    15
                );

            // Copy the original struct
            DeliveryAddress copiedAddress = originalAddress;

            // Modify the copy
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine(
                "Original Address: " +
                originalAddress.GetFullAddress()
            );

            Console.WriteLine(
                "Copied Address: " +
                copiedAddress.GetFullAddress()
            );
        }
    }
}
