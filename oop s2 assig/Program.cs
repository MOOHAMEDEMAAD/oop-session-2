using oop_s2_assig.Inheritance;

namespace oop_s2_assig
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Thero
            //Q1-> a) the class is a reference type and the struct is a value type
            //     b) the class can be inherited that reduce redundancy and best for maintenance but the struct can't be inherited
            //Q2-> a) Shipment
            //     b)ExpressShipment
            //     C)string trackingcode
            //     d)good for preformane , maintenance and reusability and it reduce redundancy  
            #endregion

            Console.Write("Enter your delivery center Name:");
            string deliveryCenterName = Console.ReadLine();
            DeliveryCenter deliveryCenter = new DeliveryCenter(deliveryCenterName);

            Console.WriteLine("Enter Standard Shipment Details......");
            Console.Write("\nTracking Code:");
            string strackingCode = Console.ReadLine();
            Console.Write("\nDescription:");
            string sdescription = Console.ReadLine();
            Console.Write("\nWeight:");
            decimal sweight = decimal.Parse(Console.ReadLine());
            Console.Write("\nDelivery Fee:");
            decimal sdeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("\nDestination Address");
            Console.Write("\nStreet:");
            string street = Console.ReadLine();
            Console.Write("\nCity:");
            string city = Console.ReadLine();
            Console.Write("\nBuilding Number:");
            int sbuildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress destination = new DeliveryAddress(street, city, sbuildingNumber);
            StandardShipment standardShipment = new StandardShipment(strackingCode, sdescription, sweight, sdeliveryFee, destination);
            if (deliveryCenter.AddShipment(standardShipment)) Console.WriteLine(" Standard Shipment Added Successfully.");

            Console.WriteLine("----------------------");

            Console.WriteLine("\nEnter Express Shipment Details.....");
            Console.Write("\nTracking Code:");
            string etrackingCode = Console.ReadLine();
            Console.Write("\nDescription:");
            string edescription = Console.ReadLine();
            Console.Write("\nWeight:");
            decimal eweight = decimal.Parse(Console.ReadLine());
            Console.Write("\nDelivery Fee:");
            decimal edeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("\nExtra Fee:");
            decimal eextraFee = decimal.Parse(Console.ReadLine());
            Console.Write("\nCity:");
            string ecity = Console.ReadLine();
            Console.Write("\nStreet:");
            string estreet = Console.ReadLine();
            Console.Write("\nBuilding Number:");
            int ebuildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress expressDestination = new DeliveryAddress(street, ecity, ebuildingNumber);
            ExpressShipment expressShipment = new ExpressShipment(etrackingCode, edescription, eweight, edeliveryFee, expressDestination, eextraFee);
            if (deliveryCenter.AddShipment(expressShipment)) Console.WriteLine("Express Shipment Added Successfully.");
            Console.WriteLine("--------------------------");

            Console.WriteLine("\nInternational Shipment DEtails.... ");
            Console.Write("\nTracking Code:");
            string itrackingCode = Console.ReadLine();
            Console.Write("\nDescription:");
            string idescription = Console.ReadLine();
            Console.Write("\nWeight:");
            decimal iweight = decimal.Parse(Console.ReadLine());
            Console.Write("\nDelivery Fee:");
            decimal ideliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("\nCustoms Fee:");
            decimal icustomsFee = decimal.Parse(Console.ReadLine());
            Console.Write("\nCountry:");
            string icountry = Console.ReadLine();
            Console.Write("\nCity:");
            string icity = Console.ReadLine();
            Console.Write("\nStreet:");
            string istreet = Console.ReadLine();
            Console.Write("\nBuilding Number:");
            int ibuildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress internationalDestination = new DeliveryAddress(istreet, icity, ibuildingNumber);
            InternationalShipment internationalShipment = new InternationalShipment(itrackingCode, idescription, iweight, ideliveryFee, internationalDestination, icustomsFee, icountry);
            if (deliveryCenter.AddShipment(internationalShipment)) Console.WriteLine("International Shipment Added Successfully.");
            Console.WriteLine("--------------------------");


            Console.WriteLine("===================================================");
            deliveryCenter.PrintAllShipments();
            Console.WriteLine("===================================================");

            Console.Write("enter tracking code to search: ");
            string searchTrackingCode = Console.ReadLine();
            Shipment foundShipment = deliveryCenter[searchTrackingCode];
            if (foundShipment != null)
            {
                Console.WriteLine("Shipment found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.WriteLine("----------------------------------------------------------------------------------------");

            Console.Write("Enter tracking code to remove shipment: ");
            string removeTrackingCode = Console.ReadLine();
            if (deliveryCenter.RemoveShipment(removeTrackingCode))
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

        }
    }
}
