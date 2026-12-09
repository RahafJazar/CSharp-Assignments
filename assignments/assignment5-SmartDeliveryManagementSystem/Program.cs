namespace assignment5_SmartDeliveryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine("\nAssignment5");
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



            Console.WriteLine("*****************************************************************");
            Console.WriteLine("\nAssignment6");
            Console.WriteLine("\nPart1-01");
            #region   Q01

            // -------------a--------------------
            Console.WriteLine("\na) :");
            Console.WriteLine("""
                 1-class is a reference type that take a reference copy when you assign to variable , so when variable assign to this class , and try to change the variable fields , the class fields also changes .
                    class default access modifier is internal , and it's fields access modifiers are private => but you can  it's fields  by any access modifiers
                   class don't have parameterless Constructor when you overload a constructor

                2-struct is a value type that take a   copy when you assign to variable , so when variable assign to this struct , and try to change the variable fields , the class fields doesn't change .
                   struct default access modifier is internal , and it's fields access modifiers are private => but you can  it's fields  by any access modifiers (except protected, private protected , internal protected) because struct doesn't inherit 
                   struct have parameterless Constructor even if   you overload a constructor

                """);




            // -------------b--------------------
            Console.WriteLine("\nb) :");
            Console.WriteLine("""
                   because class can inherit but struct cann't . 

                """);
            #endregion
            Console.WriteLine("\nPart1-02");
            #region   Q02

            // -------------a--------------------
            Console.WriteLine("\na) :");
            Console.WriteLine("""  The Parent class is : Shipment    """); 

            // -------------b--------------------
            Console.WriteLine("\nb) :");
            Console.WriteLine("""  The Child class is : ExpressShipment    """);
            // -------------c--------------------
            Console.WriteLine("\nc) :");
            Console.WriteLine("""  The Member inherited is : TrackingCode    """);
            // -------------D--------------------
            Console.WriteLine("\nD) :");
            Console.WriteLine("""
                  To achieve two principles of solid principles : Single Responsiblity / Liskov Substitution  
                  => one type contains (common fields & events )  and create classes inherited from this type which have a  ( is a ) with it  .
                  => For more clean code also and decrease the duplicate coded which do same logic 
                """);
            #endregion
        }
    }
}
