namespace oop_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //DelivaryAddress del1 = new DelivaryAddress("Cairo", "Elmoez", 20);
            //del1.GetFullAddress();
            //DelivaryAddress del2 = del1;
            //del2.City = "Elgiza";
            //del2.Street = "Elharam";
            //del2.BuildingNumber = 12;
            //del2.GetFullAddress();


            Console.Write("Enter Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\nEnter Standard Shipment Data");

            Console.Write("Tracking Code: ");
            string trackingCode1 = Console.ReadLine();

            Console.Write("Description: ");
            string description1 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight1 = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee1 = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city1 = Console.ReadLine();

            Console.Write("Street: ");
            string street1 = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber1 = int.Parse(Console.ReadLine());

            DeliveryAddress address1 = new DeliveryAddress(city1, street1, buildingNumber1);

            StandardShipment standard = new StandardShipment(
                trackingCode1, description1, weight1, deliveryFee1, address1
            );

            Console.WriteLine("\nEnter Express Shipment Data");

            Console.Write("Tracking Code: ");
            string trackingCode2 = Console.ReadLine();

            Console.Write("Description: ");
            string description2 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight2 = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee2 = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city2 = Console.ReadLine();

            Console.Write("Street: ");
            string street2 = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber2 = int.Parse(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address2 = new DeliveryAddress(city2, street2, buildingNumber2);

            ExpressShipment express = new ExpressShipment(
                trackingCode2, description2, weight2, deliveryFee2, address2, extraFee
            );

            Console.WriteLine("\nEnter International Shipment Data");

            Console.Write("Tracking Code: ");
            string trackingCode3 = Console.ReadLine();

            Console.Write("Description: ");
            string description3 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight3 = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee3 = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city3 = Console.ReadLine();

            Console.Write("Street: ");
            string street3 = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber3 = int.Parse(Console.ReadLine());

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address3 = new DeliveryAddress(city3, street3, buildingNumber3);

            InternationalShipment international = new InternationalShipment(
                trackingCode3, description3, weight3, deliveryFee3,
                address3, destinationCountry, customsFee
            );

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine("\nAll Shipments:");
            center.PrintAllShipments();

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment searchedShipment = center[searchCode];

            if (searchedShipment != null)
            {
                searchedShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\nRemaining Shipments:");
            center.PrintAllShipments();

            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            DeliveryCenter Center = new DeliveryCenter();

            center.Driver = driver;

            Console.WriteLine("Driver Information:");
            Console.WriteLine($"ID: {center.Driver.DriverId}");
            Console.WriteLine($"Name: {center.Driver.FullName}");
            Console.WriteLine($"Phone: {center.Driver.PhoneNumber}");
        }
        }
    }



