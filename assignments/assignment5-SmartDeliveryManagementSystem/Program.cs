namespace assignment5_SmartDeliveryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\nPart1-01");
            #region Part-1: Q01
            //a) DeliveryAddress is struct , so it is  value type ->  it will not  modified because it take a copy of it 
            //b) Customer is class  , so it is  reference type ->  it will  modified because it take a  reference of it 

            #endregion
            Console.WriteLine("\nPart1-02");
            #region Part-1: Q02
            //a) 1-Public fields must be private and must be properties not fields , 2-Here no validation was handled so anyone can directly change on value of the fields like DeliveryFee or Weight , 
            //b) private fields and public properties  -> public proprties you can get or set it depend on validation , and the propety modify on the  private field , we can only create a public property(auto-implemented property ) and the compiler will create a field in the IL.  

            #endregion


            Console.WriteLine("\nPart2-01");
            #region Part-2: Q01

            DeliveryAddress deliveryAddress1 = new DeliveryAddress("Amman", "Marka", 5);
            DeliveryAddress deliveryAddress2 = new DeliveryAddress("Aqaba", "sharm", 6);
            Console.WriteLine("DeliverAddress1 :" + deliveryAddress1.GetFullAddress());
            Console.WriteLine("DeliverAddress2 :" + deliveryAddress2.GetFullAddress());
            deliveryAddress2 = deliveryAddress1;
            Console.WriteLine("DeliverAddress1 :" + deliveryAddress1.GetFullAddress());
            Console.WriteLine("DeliverAddress2 :" + deliveryAddress2.GetFullAddress());
            deliveryAddress1.Street = "Tabrbour";
            Console.WriteLine("DeliverAddress1 :" + deliveryAddress1.GetFullAddress());
            Console.WriteLine("DeliverAddress2 :" + deliveryAddress2.GetFullAddress());
            #endregion

            Console.WriteLine("\nPart1-02");
            #region Part-2: Q02

            Shipment shipment = new Shipment("RT04", "Ship0", 45, 2, new DeliveryAddress("Amman", "Swelih", 45));
            shipment.PrintShipment();
            #endregion
        }
    }
}
