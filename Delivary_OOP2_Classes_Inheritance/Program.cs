using System;

namespace Delivary_OOP2_Classes_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine()!;

            DeliveryCenter deliveryCenter = new DeliveryCenter(centerName);

            Console.WriteLine("\nEnter Standard Shipment Data:");

            Console.Write("Tracking Code: ");
            string standardCode = Console.ReadLine()!;

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine()!;

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine()!);

            Console.Write("Delivery Fee: ");
            decimal standardFee = decimal.Parse(Console.ReadLine()!);

            Console.Write("Address City: ");
            string standardCity = Console.ReadLine()!;

            Console.Write("Address Street: ");
            string standardStreet = Console.ReadLine()!;

            Console.Write("Building Number: ");
            int standardBuilding = int.Parse(Console.ReadLine()!);

            DeliveryAddress standardAddress =
                new DeliveryAddress(standardCity, standardStreet, standardBuilding);

            StandardShipment standardShipment =
                new StandardShipment(standardCode, standardDescription, standardWeight, standardFee, standardAddress);


            Console.WriteLine("\nEnter Express Shipment Data:");

            Console.Write("Tracking Code: ");
            string expressCode = Console.ReadLine()!;

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine()!;

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine()!);

            Console.Write("Delivery Fee: ");
            decimal expressFee = decimal.Parse(Console.ReadLine()!);

            Console.Write("Address City: ");
            string expressCity = Console.ReadLine()!;

            Console.Write("Address Street: ");
            string expressStreet = Console.ReadLine()!;

            Console.Write("Building Number: ");
            int expressBuilding = int.Parse(Console.ReadLine()!);

            DeliveryAddress expressAddress =
                new DeliveryAddress(expressCity, expressStreet, expressBuilding);

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine()!);

            ExpressShipment expressShipment =
                new ExpressShipment(expressCode, expressDescription, expressWeight, expressFee, expressAddress, extraFee);


            Console.WriteLine("\nEnter International Shipment Data:");

            Console.Write("Tracking Code: ");
            string internationalCode = Console.ReadLine()!;

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine()!;

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine()!);

            Console.Write("Delivery Fee: ");
            decimal internationalFee = decimal.Parse(Console.ReadLine()!);

            Console.Write("Address City: ");
            string internationalCity = Console.ReadLine()!;

            Console.Write("Address Street: ");
            string internationalStreet = Console.ReadLine()!;

            Console.Write("Building Number: ");
            int internationalBuilding = int.Parse(Console.ReadLine()!);

            DeliveryAddress internationalAddress =
                new DeliveryAddress(internationalCity, internationalStreet, internationalBuilding);

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine()!;

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine()!);

            InternationalShipment internationalShipment =
                new InternationalShipment(internationalCode, internationalDescription, internationalWeight, internationalFee, internationalAddress, destinationCountry, customsFee);


            if (deliveryCenter.AddShipment(standardShipment))
                Console.WriteLine("\nShipment Added Successfully.");

            if (deliveryCenter.AddShipment(expressShipment))
                Console.WriteLine("Shipment Added Successfully.");

            if (deliveryCenter.AddShipment(internationalShipment))
                Console.WriteLine("Shipment Added Successfully.");

            Console.WriteLine(" ================Output================ ");
            Console.WriteLine($"\nDelivery Center : {deliveryCenter.CenterName}");
            deliveryCenter.PrintAllShipments();


            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine()!;

            Shipment? foundShipment = deliveryCenter[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine()!;

            if (deliveryCenter.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
                Console.WriteLine("\nRemaining Shipments");
                deliveryCenter.PrintAllShipments();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }
        }
    }
}