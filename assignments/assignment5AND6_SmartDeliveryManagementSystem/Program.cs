using assignment5_SmartDeliveryManagementSystem.Shipments;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;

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

            Console.WriteLine("\nPart2-02");
            #region Part-2: Q02

            Shipment shipment = new Shipment("RT04", "Ship0", 45, 2, new DeliveryAddress("Amman", "Swelih", 45));
            shipment.PrintShipment();
            #endregion

            
            Console.WriteLine("\n************************Part2-06**********************************");
           #region Part-2: Q06
            DeliveryCenter center = new DeliveryCenter();
            Console.WriteLine("\n------Determine Size Of Shipments  -----");
          
            bool IsSizeOfShipmentTrue;
            int size;
            do
            {
                Console.Write($"Enter Shipment Size: ");
                string ShipmentSizeInp = Console.ReadLine() ?? "";
                IsSizeOfShipmentTrue = int.TryParse(ShipmentSizeInp, out   size)
                                       && size <= 20 
                                       && size > 0;
                if (!IsSizeOfShipmentTrue)
                {
                    Console.WriteLine("Invalid Input! Please enter a number between 1 and 20.");
                }

            } while (!IsSizeOfShipmentTrue);
          
         




            //a,b,c
     Console.WriteLine("\n((((part2-06-a-b-c))))");
            string trackingCode; 
            for ( int i =0;i < size; i++)
            {
               
                Console.WriteLine($"**************Enter Shipment{i+1} Data**************** ");
                Console.Write($"1)Tracking Code :   " );
                trackingCode = Console.ReadLine() ?? ""; 
                Console.Write($"2)Description  : " );
                 string decription = Console.ReadLine() ?? "";
               
                bool isWeight;
                double weightresult;
               do {
                    Console.Write($"3)Weight : ");
                    string weightInp = Console.ReadLine() ?? "";
                    isWeight = double.TryParse(weightInp, out   weightresult) && weightresult > 0;
                    if (!isWeight)
                    {
                        Console.WriteLine("Wrong Weight , enter valid weight");
                    }

                } while (!isWeight);
                
                
               

                bool isDelivery;
                decimal deliveryresult;
                do
                {
                    Console.Write($"4)DeliverFee : ");
                    string deliveryInp = Console.ReadLine() ?? "";
                    isDelivery = decimal.TryParse(deliveryInp, out deliveryresult) && deliveryresult > 0;
                    if (!isDelivery)
                    {
                        Console.WriteLine("Wrong Weight , enter valide weight");
                    }

                } while (!isWeight);

                
                Console.Write($"5)City  : ");
               string city= Console.ReadLine() ?? "";
                Console.Write($"6)Street  : ");
               string street= Console.ReadLine() ?? "";
                Console.Write($"7)Building Number  : ");
                bool isTrueBuildNo = int.TryParse(Console.ReadLine(), out int buildingNO);
                DeliveryAddress destination;
                if (isTrueBuildNo)
                {
                   destination = new DeliveryAddress(city, street, buildingNO);
                    Shipment sh = new Shipment(trackingCode, decription, weightresult, deliveryresult, destination);

                    //add Shimpent to Center
                    center.AddShipment(sh);
                }

     
            }

            //d
            Console.WriteLine("\n((((part2-06-d))))");
            center.PrintAllShipments();

            //e,f,g
            Console.WriteLine("\n((((part2-06-e-f-g))))");
            Console.WriteLine("\n\n-----Search On Shipment By Tracking Code -----");
            Console.Write("Enter Tracking Code to search :");
            trackingCode = Console.ReadLine() ?? "";
           if(center[trackingCode] !=null)
            {
                Console.WriteLine($"Found  :{center[trackingCode].TrackingCode+ '-'+ center[trackingCode].Description} ");
            }
            else
            {
                Console.WriteLine($"Shipment Not Found ");
            }



            //h
            Console.WriteLine("\n((((part2-06-h))))");
            //Struct is value type -> it take a copy when you assign to variable , so any change will no affect 
            DeliveryAddress dv1 = new DeliveryAddress("Amman", "Marka", 45);
            DeliveryAddress dv2 = new DeliveryAddress("Irbid", "Harta", 22);
            Console.WriteLine($""" 
                Before Copy is :
                 dv1 : {dv1.GetFullAddress()},
                 dv2:{dv2.GetFullAddress()}
                """);
            dv2 = dv1;
            dv2.City = "Aqaba";

            Console.WriteLine($""" 
                After Copy is :
                 dv1 : {dv1.GetFullAddress()},
                 dv2:{dv2.GetFullAddress()}
                """); 
            #endregion



            Console.WriteLine("*****************************************************************");
            Console.WriteLine("\n\nAssignment6");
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
            
            Console.WriteLine("""a):  The Parent class is : Shipment """); 

            // -------------b--------------------
          
            Console.WriteLine("""b): The Child class is : ExpressShipment    """);
            // -------------c--------------------
         
            Console.WriteLine("""c): The Member inherited is : TrackingCode    """);
            // -------------D--------------------
            Console.WriteLine("\nD):");
            Console.WriteLine("""
                  To achieve two principles of solid principles : Single Responsiblity / Liskov Substitution  
                  => one type contains (common fields & events )  and create classes inherited from this type which have a  ( is a ) with it  .
                  => For more clean code also and decrease the duplicate coded which do same logic 
                """);
            #endregion
            Console.WriteLine("\nPart2-04");
            #region   Q04 
            Console.WriteLine("""
                 We applied Ineritance here
                 -Shipment class is the parent class 
                 -ExpressShipment ,StandardShipment ,InternationalShipment  clasess  inherits fields and mehods from the parent class (Shipment)
                 """);
            #endregion
            Console.WriteLine("\nPart2-05");
            #region   Q05
            DeliveryCenter center_assignment6 = new DeliveryCenter();
            Console.Write("Enter Delivery Center :");
            string center_ = Console.ReadLine();
            center_assignment6.centerName = center_;
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine("Choose Shipment Type:");
                Console.WriteLine("1- Express Shipment");
                Console.WriteLine("2- Standard Shipment");
                Console.WriteLine("3- International Shipment");

                string choice = Console.ReadLine() ?? "";

                Console.WriteLine($"**************Enter Shipment Data**************** ");
                Console.Write($"1)Tracking Code :   ");
                string  trackingCode6 = Console.ReadLine() ?? "";
                Console.Write($"2)Description  : ");
                string decription = Console.ReadLine() ?? "";

                bool isWeight;
                double weightresult;
                do
                {
                    Console.Write($"3)Weight : ");
                    string weightInp = Console.ReadLine() ?? "";
                    isWeight = double.TryParse(weightInp, out weightresult) && weightresult > 0;
                    if (!isWeight)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Wrong Weight , enter valid weight");
                        Console.BackgroundColor = ConsoleColor.Black;
                    }

                } while (!isWeight);




                bool isDelivery;
                decimal deliveryresult;
                do
                {
                    Console.Write($"4)DeliverFee : ");
                    string deliveryInp = Console.ReadLine() ?? "";
                    isDelivery = decimal.TryParse(deliveryInp, out deliveryresult) && deliveryresult > 0;
                    if (!isDelivery)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Wrong Delivery Fee , enter valid Delivery Fee");
                        Console.BackgroundColor = ConsoleColor.Black;
                    }

                } while (!isDelivery);


                Console.Write($"5)City  : ");
                string city = Console.ReadLine() ?? "";
                Console.Write($"6)Street  : ");
                string street = Console.ReadLine() ?? "";
                Console.Write($"7)Building Number  : ");
                bool isTrueBuildNo = int.TryParse(Console.ReadLine(), out int buildingNO);
                DeliveryAddress destination;
                if (isTrueBuildNo)
                {
                    destination = new DeliveryAddress(city, street, buildingNO);
                    Shipment sh;
                    switch (choice)
                    {
                        case "1":
                            decimal extrafeeRes;
                            bool isExtraFee;
                            do
                            {
                                Console.Write($"8)ExtraFee : ");
                                string extrafeeInp = Console.ReadLine() ?? "";
                                isExtraFee= decimal.TryParse(extrafeeInp, out extrafeeRes) && extrafeeRes > 0;
                                if (!isExtraFee)
                                {
                                    Console.WriteLine("Wrong Extra Fee , enter valid  Extra Fee");
                                }

                            } while (!isExtraFee);
                            sh = new ExpressShipment(trackingCode6, decription, weightresult, deliveryresult, destination,extrafeeRes);
                            break;
                        case "2":
                            sh = new StandardShipment(trackingCode6, decription, weightresult, deliveryresult, destination);
                            break;
                        case "3":
                            decimal customfeeRes;
                            bool isCustomFee;
                            do
                            {
                                Console.Write($"8)CustomFee : ");
                                string customafeeInp = Console.ReadLine() ?? "";
                                isCustomFee = decimal.TryParse(customafeeInp, out customfeeRes) && customfeeRes > 0;
                                if (!isCustomFee)
                                {
                                    Console.WriteLine("Wrong Custom Fee , enter valid Custom Fee");
                                }

                            } while (!isCustomFee);
                            Console.Write($"9)Destination Country  : ");
                            string destinationCountry = Console.ReadLine() ?? "";
                            sh = new InternationalShipment(trackingCode6, decription, weightresult, deliveryresult, destination ,customfeeRes , destinationCountry);
                            break;
                        default:
                            sh = new Shipment(trackingCode6, decription, weightresult, deliveryresult, destination);
                            break;
                    }
                    //add Shimpent to Center
                    center_assignment6.AddShipment(sh);


              


                }


            }
            //8.print all shipments 
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.Write("\n=============================================================\n");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Delivery ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("Center  ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($": {center_assignment6.centerName}  ");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.Write("\n=============================================================\n");
            Console.ForegroundColor = ConsoleColor.White;
            center_assignment6.PrintAllShipments();
            Console.Write("\n=============================================================\n");
            Console.Write("\n=============================================================\n");
            Console.WriteLine($":  Enter Tracking Code To remove  ");
            string trackRemove = Console.ReadLine() ?? "";
            bool isRemovedShipment = center_assignment6.RemoveShipment(trackRemove);
            if (isRemovedShipment)
            {
                Console.WriteLine("Shipment Removed Successfully ");
            }

            //9.print remaining shipments 
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.Write("\n=============================================================\n");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Remaining Shipments");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.Write("\n=============================================================\n");
            Console.ForegroundColor = ConsoleColor.White;
            center_assignment6.PrintAllShipments();
            #endregion
        }
    }
}
