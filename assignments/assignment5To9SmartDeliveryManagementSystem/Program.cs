using assignment5_SmartDeliveryManagementSystem.Interfaces;
using assignment5_SmartDeliveryManagementSystem.Shipments;
using System.Data;

namespace assignment5_SmartDeliveryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n========== Assignments Menu ==========");
                Console.WriteLine("1- Run Assignment 5");
                Console.WriteLine("2- Run Assignment 6");
                Console.WriteLine("3- Run Assignment 7");
                Console.WriteLine("4- Run Assignment 8");
                Console.WriteLine("5- Run Assignment 9");
                Console.WriteLine("0- Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        RunAssignment5();
                        break;

                    case "2":
                        RunAssignment6();
                        break;
                    case "3":
                        RunAssignment7();
                        break;
                    case "4":
                        RunAssignment8();
                        break;
                    case "5":
                        RunAssignment9();
                        break;

                    case "0":
                        exit = true;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please choose 1, 2, or 0.");
                        break;
                }
            }
        }

        // ======================== ASSIGNMENT 5 ========================

        static void RunAssignment5()
        {
            Console.WriteLine("\n========== Assignment 5 ==========");

            // Part 1 - Q01
            Console.WriteLine("\nPart 1 - Q01");
            // a) DeliveryAddress is a struct, so it is a value type.
            //    Assigning it to another variable copies its value.
            // b) Customer is a class, so it is a reference type.
            //    Assigning it to another variable copies the reference.

            // Part 1 - Q02
            Console.WriteLine("\nPart 1 - Q02");
            // a) Public fields allow direct changes without validation.
            // b) Private fields with public properties provide controlled access.
            //    Properties can apply validation before changing the field.

            // Part 2 - Q01
            Console.WriteLine("\nPart 2 - Q01");

            DeliveryAddress deliveryAddress1 =
                new DeliveryAddress("Amman", "Marka", 5);

            DeliveryAddress deliveryAddress2 =
                new DeliveryAddress("Aqaba", "Sharm", 6);

            Console.WriteLine("DeliveryAddress1: " + deliveryAddress1.GetFullAddress());
            Console.WriteLine("DeliveryAddress2: " + deliveryAddress2.GetFullAddress());

            deliveryAddress2 = deliveryAddress1;

            Console.WriteLine("\nAfter assigning deliveryAddress1 to deliveryAddress2:");
            Console.WriteLine("DeliveryAddress1: " + deliveryAddress1.GetFullAddress());
            Console.WriteLine("DeliveryAddress2: " + deliveryAddress2.GetFullAddress());

            deliveryAddress1.Street = "Tabrbour";

            Console.WriteLine("\nAfter changing deliveryAddress1.Street:");
            Console.WriteLine("DeliveryAddress1: " + deliveryAddress1.GetFullAddress());
            Console.WriteLine("DeliveryAddress2: " + deliveryAddress2.GetFullAddress());

            // Part 2 - Q02
            Console.WriteLine("\nPart 2 - Q02");

            //Shipment shipment = new Shipment(
            //    "RT04",
            //    "Ship0",
            //    45,
            //    2,
            //    new DeliveryAddress("Amman", "Swelih", 45));

            //shipment.PrintShipment();

            // Part 2 - Q06
            RunAssignment5ShipmentManagement();
        }

        static void RunAssignment5ShipmentManagement()
        {
            Console.WriteLine("\n========== Assignment 5 - Part 2 Q06 ==========");

            DeliveryCenter center = new DeliveryCenter();

            int size = ReadShipmentCount();

            // a, b, c - Create and add shipments
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"\n************** Enter Shipment {i + 1} Data **************");

                Console.Write("1) Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("2) Description: ");
                string description = Console.ReadLine() ?? "";

                double weight;
                bool isWeightValid;

                do
                {
                    Console.Write("3) Weight: ");
                    string weightInput = Console.ReadLine() ?? "";

                    isWeightValid =
                        double.TryParse(weightInput, out weight) && weight > 0;

                    if (!isWeightValid)
                        Console.WriteLine("Invalid weight. Please enter a number greater than zero.");

                } while (!isWeightValid);

                decimal deliveryFee;
                bool isDeliveryFeeValid;

                do
                {
                    Console.Write("4) Delivery Fee: ");
                    string deliveryInput = Console.ReadLine() ?? "";

                    isDeliveryFeeValid =
                        decimal.TryParse(deliveryInput, out deliveryFee) && deliveryFee > 0;

                    if (!isDeliveryFeeValid)
                        Console.WriteLine("Invalid delivery fee. Please enter a number greater than zero.");

                } while (!isDeliveryFeeValid);

                Console.Write("5) City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("6) Street: ");
                string street = Console.ReadLine() ?? "";

                int buildingNumber;
                bool isBuildingNumberValid;

                do
                {
                    Console.Write("7) Building Number: ");
                    isBuildingNumberValid =
                        int.TryParse(Console.ReadLine(), out buildingNumber) && buildingNumber > 0;

                    if (!isBuildingNumberValid)
                        Console.WriteLine("Invalid building number. Please enter a positive integer.");

                } while (!isBuildingNumberValid);

                DeliveryAddress destination =
                    new DeliveryAddress(city, street, buildingNumber);

                //Shipment newShipment = new Shipment(
                //    trackingCode,
                //    description,
                //    weight,
                //    deliveryFee,
                //    destination);

                //center.AddShipment(newShipment);
            }

            // d - Print all shipments
            Console.WriteLine("\nAll Shipments:");
            center.PrintAllShipments();

            // e, f, g - Search by tracking code
            Console.WriteLine("\nSearch Shipment By Tracking Code");
            Console.Write("Enter Tracking Code: ");
            string searchTrackingCode = Console.ReadLine() ?? "";

            Shipment foundShipment = center[searchTrackingCode];

            if (foundShipment != null)
            {
                Console.WriteLine(
                    $"Found: {foundShipment.TrackingCode} - {foundShipment.Description}");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            // h - Demonstrate struct value-type behavior
            Console.WriteLine("\nDemonstrating DeliveryAddress Struct Copy:");

            DeliveryAddress dv1 =
                new DeliveryAddress("Amman", "Marka", 45);

            DeliveryAddress dv2 =
                new DeliveryAddress("Irbid", "Harta", 22);

            Console.WriteLine($"""
                Before Copy:
                dv1: {dv1.GetFullAddress()}
                dv2: {dv2.GetFullAddress()}
                """);

            dv2 = dv1;
            dv2.City = "Aqaba";

            Console.WriteLine($"""
                After Copy and changing dv2.City:
                dv1: {dv1.GetFullAddress()}
                dv2: {dv2.GetFullAddress()}
                """);
        }

        // ======================== ASSIGNMENT 6 ========================

        static void RunAssignment6()
        {
            Console.WriteLine("\n========== Assignment 6 ==========");

            // Part 1 - Q01
            Console.WriteLine("\nPart 1 - Q01");

            Console.WriteLine("""
                1- Class is a reference type. Assigning an object to another variable
                   copies the reference, so both variables refer to the same object.
                   A class's default access modifier is internal, and class fields
                   are private by default.
                   If you declare a constructor, the compiler does not provide
                   the default parameterless constructor automatically.

                2- Struct is a value type. Assigning it to another variable copies
                   its value, so changing the copy does not change the original.
                   A struct's default access modifier is internal, and its fields
                   are private by default.
                   Structs cannot inherit from another class or struct.
                """);

            Console.WriteLine("\nb) A class can inherit from another class, but a struct cannot.");

            // Part 1 - Q02
            Console.WriteLine("\nPart 1 - Q02");

            Console.WriteLine("a) The Parent class is: Shipment");
            Console.WriteLine("b) The Child class is: ExpressShipment");
            Console.WriteLine("c) An inherited member is: TrackingCode");

            Console.WriteLine("""
                d) Inheritance allows common data and behavior to be placed
                   in a base class, while derived classes add or customize
                   their own behavior. This reduces code duplication and
                   supports code reuse and polymorphism.
                """);

            // Part 2 - Q04
            Console.WriteLine("\nPart 2 - Q04");

            Console.WriteLine("""
                Inheritance is applied here:
                - Shipment is the parent class.
                - ExpressShipment, StandardShipment, and InternationalShipment
                  inherit from Shipment.
                """);

            // Part 2 - Q05
            RunAssignment6ShipmentManagement();
        }

        static void RunAssignment6ShipmentManagement()
        {
            Console.WriteLine("\n========== Assignment 6 - Part 2 Q05 ==========");

            DeliveryCenter center = new DeliveryCenter();

            Console.Write("Enter Delivery Center Name: ");
            center.centerName = Console.ReadLine() ?? "";

            // Read a separate count for Assignment 6.
            // Do not reuse Assignment 5's size variable.
            int size = ReadShipmentCount();

            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"\n************** Enter Shipment {i + 1} Data **************");
                Console.WriteLine("Choose Shipment Type:");
                Console.WriteLine("1- Express Shipment");
                Console.WriteLine("2- Standard Shipment");
                Console.WriteLine("3- International Shipment");

                string choice;
                do
                {
                    Console.Write("Your choice: ");
                    choice = Console.ReadLine() ?? "";

                    if (choice != "1" && choice != "2" && choice != "3")
                        Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");

                } while (choice != "1" && choice != "2" && choice != "3");

                Console.Write("1) Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("2) Description: ");
                string description = Console.ReadLine() ?? "";

                double weight;
                bool isWeightValid;

                do
                {
                    Console.Write("3) Weight: ");
                    string weightInput = Console.ReadLine() ?? "";

                    isWeightValid =
                        double.TryParse(weightInput, out weight) && weight > 0;

                    if (!isWeightValid)
                        Console.WriteLine("Invalid weight. Please enter a number greater than zero.");

                } while (!isWeightValid);

                decimal deliveryFee;
                bool isDeliveryFeeValid;

                do
                {
                    Console.Write("4) Delivery Fee: ");
                    string deliveryInput = Console.ReadLine() ?? "";

                    isDeliveryFeeValid =
                        decimal.TryParse(deliveryInput, out deliveryFee) && deliveryFee > 0;

                    if (!isDeliveryFeeValid)
                        Console.WriteLine("Invalid delivery fee. Please enter a number greater than zero.");

                } while (!isDeliveryFeeValid);

                Console.Write("5) City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("6) Street: ");
                string street = Console.ReadLine() ?? "";

                int buildingNumber;
                bool isBuildingNumberValid;

                do
                {
                    Console.Write("7) Building Number: ");
                    isBuildingNumberValid =
                        int.TryParse(Console.ReadLine(), out buildingNumber) && buildingNumber > 0;

                    if (!isBuildingNumberValid)
                        Console.WriteLine("Invalid building number. Please enter a positive integer.");

                } while (!isBuildingNumberValid);

                DeliveryAddress destination =
                    new DeliveryAddress(city, street, buildingNumber);

                Shipment newShipment;

                switch (choice)
                {
                    case "1":
                        decimal extraFee;
                        bool isExtraFeeValid;

                        do
                        {
                            Console.Write("8) Extra Fee: ");
                            string extraFeeInput = Console.ReadLine() ?? "";

                            isExtraFeeValid =
                                decimal.TryParse(extraFeeInput, out extraFee) && extraFee > 0;

                            if (!isExtraFeeValid)
                                Console.WriteLine("Invalid extra fee. Please enter a number greater than zero.");

                        } while (!isExtraFeeValid);

                        newShipment = new ExpressShipment(
                            trackingCode,
                            description,
                            weight,
                            deliveryFee,
                            destination,
                            extraFee);
                        break;

                    case "2":
                        newShipment = new StandardShipment(
                            trackingCode,
                            description,
                            weight,
                            deliveryFee,
                            destination);
                        break;

                    case "3":
                        decimal customsFee;
                        bool isCustomsFeeValid;

                        do
                        {
                            Console.Write("8) Customs Fee: ");
                            string customsFeeInput = Console.ReadLine() ?? "";

                            isCustomsFeeValid =
                                decimal.TryParse(customsFeeInput, out customsFee) && customsFee > 0;

                            if (!isCustomsFeeValid)
                                Console.WriteLine("Invalid customs fee. Please enter a number greater than zero.");

                        } while (!isCustomsFeeValid);

                        Console.Write("9) Destination Country: ");
                        string destinationCountry = Console.ReadLine() ?? "";

                        newShipment = new InternationalShipment(
                            trackingCode,
                            description,
                            weight,
                            deliveryFee,
                            destination,
                            customsFee,
                            destinationCountry);
                        break;

                    default:
                        // This case should not be reached because choice is validated above.
                        continue;
                }

                center.AddShipment(newShipment);
            }

            // Print all shipments
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("\n=============================================================");
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write("Delivery Center: ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(center.centerName);

            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("=============================================================");
            Console.ForegroundColor = ConsoleColor.White;

            center.PrintAllShipments();

            // Remove a shipment
            Console.Write("\nEnter Tracking Code to remove: ");
            string trackingCodeToRemove = Console.ReadLine() ?? "";

            bool isRemoved = center.RemoveShipment(trackingCodeToRemove);

            if (isRemoved)
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found. Nothing was removed.");

            // Print remaining shipments
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("\n=============================================================");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Remaining Shipments");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("=============================================================");
            Console.ForegroundColor = ConsoleColor.White;

            center.PrintAllShipments();

            Console.ResetColor();
        }

        // Shared input helper. Each assignment calls it separately.
        static int ReadShipmentCount()
        {
            bool isValid;
            int size;

            do
            {
                Console.Write("Enter Shipment Size (1-20): ");
                string input = Console.ReadLine() ?? "";

                isValid =
                    int.TryParse(input, out size) &&
                    size >= 1 &&
                    size <= 20;

                if (!isValid)
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 20.");

            } while (!isValid);

            return size;
        }


        //========================ASSIGNMENT 7==============================

        static void RunAssignment7()
        {
            Console.WriteLine("\n========== Assignment 7 ==========");

            RunAssignment7Part1();

            // Part 2 
            RunAssignment7Part2();
        }

        static void RunAssignment7Part1()
        {
            Console.WriteLine("\nPart 1 - Q01");

            Console.WriteLine("""
        (A) Method Overloading:
        Same method name with different parameters.
        The difference can be in number, types, or order of parameters.

        Method Overriding:
        A child class provides a different implementation
        of an inherited virtual or abstract method using override.

        (B) Static Binding (Early Binding):
        Method selection happens at compile time.
        Example: Method Hiding using new.

        Dynamic Binding (Late Binding):
        Method selection happens at runtime depending
        on the actual object type.
        Example: Method Overriding using virtual and override.
        """);

            Console.WriteLine("\nPart 1 - Q02");

            Console.WriteLine("""
        (A) Sealed Keyword:
        Prevents other classes from inheriting from a sealed class.

        Example:
        sealed class Parent { }

        (B) Sealed Class:
        Prevents inheritance.

        Sealed Override Method:
        Prevents further derived classes from overriding
        that method again.
        """);
        }


        static void RunAssignment7Part2()
        {
            //Main Checklist

            //b.create delivey center
            DeliveryCenter delivery = new DeliveryCenter();
            //d.StandardShipment
            StandardShipment standardShipm = new StandardShipment("STD01", "Books", 3.5, 15m, new DeliveryAddress("Irbid", "harta", 20));
            //e.ExpressShipment
            ExpressShipment expressShipm = new ExpressShipment("EXP10" , "Laptop", 2.5 , 15m , new DeliveryAddress("Amman" ,"marka" , 34),10m);
            //f.InternationalShipment
            InternationalShipment internationalShipm = new InternationalShipment("INT33" , "Clothes", 5.0 , 30m , new DeliveryAddress("Blqa" ,"umQais" , 117),25m , "Jordan");
            //g.Add all shipments to Delivery Center
            delivery.AddShipment(standardShipm);
            delivery.AddShipment(expressShipm);
            delivery.AddShipment(internationalShipm);
            //h.print all shipments
            delivery.PrintAllShipments();
            //i.call DeliveryHelper .printShipmentDetails() for each shipment
            Console.WriteLine("\n\n\n-----Call DeliveryHelper .printShipmentDetails() for each shipment---\n");
            DeliveryHelper.PrintShipmentDetail(standardShipm);
            DeliveryHelper.PrintShipmentDetail(expressShipm);
            DeliveryHelper.PrintShipmentDetail(internationalShipm);
            //j.Demonstrate both versions of UpdateWeight => for ex on StandardShipment
            //First Verion
            standardShipm.UpdateWeight(3.23);
            Console.WriteLine("\n\nAfter First Update :");
            standardShipm.PrintShipment();

            //second version
            standardShipm.UpdateWeight(5.27, 0.4);
            Console.WriteLine("\nAfter Second Update :");
            standardShipm.PrintShipment();


            //k.Create Shipment[]  & print all in the loop
            Console.WriteLine("\n\n\n----- Print all Shipment[] items using loop---\n");
            Shipment[] shipments = [standardShipm, expressShipm,internationalShipm];
            foreach(Shipment shipment in shipments)
            {
                shipment.PrintShipment();

            }
            //l.Demonstrate Sealed Class & Sealed Method
            //Sealed class: No one (class) can inherit it.  ====> Sealed class (prevent inheritance)
            //sealed Method : when you point the method as sealed method, the derived class cannot override this method  even if it was pointed as virtual ===>Sealed Method (prevent override)


 
        }



        //========================ASSIGNMENT 8==============================

        static void RunAssignment8()
        {
            Console.WriteLine("\n========== Assignment 8 ==========");

            RunAssignment8Part1();

            // Part 2 
            RunAssignment8Part2();
        }


        static void RunAssignment8Part1()
        {
            Console.WriteLine("\nPart 1 - Q01");

            Console.WriteLine("""
        (A) Abstraction :
        We use it to hide entire implementation of the class
        > and when we use abstract key with the class , means you cann't create object from it  

        (B)  Why Abstraction Considered of four pillars OOP :
        because it allows us to hide unnecessary implementation details and expose only the essential features of an object. 
        The user Only know ""what"" this object do , but not know ""how"" it does it . 
        """);

            Console.WriteLine("\nPart 1 - Q02");

            Console.WriteLine("""
        (A) Difference  Abstract classes  & interfaces:
        abstract class  =>
        1- it's a class (Is-a Relationship) ,  you can iherit it , but you cann't create object from it (it cann't be instantiated ) .
        2- It's can include fields , methods(concrete & abstract methods ) , constructors .

        interface =>
        1- It's a Contract (Not have a relationship) , you can't inherit it , and you cann't create object from it (it cann't be instantiated ) .
        2- It's cann't contain instance fields . 
        3- It can contain method declaration & method defaultt implementation ( certainly supported in C#8).

        B)When I would choose interface instead of Abstract Class 
        1-If there's No relation ship between types who have same behavior , Ex:Animal & personcan Eat but they don't have a "IS-a" relationship.
       

        C)Multipe Inherit & Multiple Interfaces implement.
        Multipe Inherit classes => You cann't
         Multiple Interfaces implement => Yes ,I can 
        
        """);
        }


        static void RunAssignment8Part2()
        {
            //Main Checklist

            //.create delivey center
            DeliveryCenter delivery = new DeliveryCenter();
            //a.StandardShipment
            StandardShipment standardShipm = new StandardShipment("SH001", "Laptop", 9, 50m, new DeliveryAddress("Irbid", "harta", 20));
            //b.ExpressShipment
            ExpressShipment expressShipm = new ExpressShipment("SH002", "TV", 5, 60m, new DeliveryAddress("Amman", "marka", 34), 30m);
            //c.InternationalShipment
            InternationalShipment internationalShipm = new InternationalShipment("SH003", "XBox", 15, 80m, new DeliveryAddress("quala", "bkhanus", 117), 25m, "Germany");
            //d.Add all shipments to Delivery Center
            delivery.AddShipment(standardShipm);
            delivery.AddShipment(expressShipm);
            delivery.AddShipment(internationalShipm);
            //e.print all shipments
            delivery.PrintAllShipments();
            //f.Prnt the tracking status  for each shipment
            Console.WriteLine("\n\n\n----Tracking  status---\n");
            DeliveryReport.PrintShipment((ITrackable)standardShipm);
            DeliveryReport.PrintShipment((ITrackable)expressShipm);
            DeliveryReport.PrintShipment((ITrackable)internationalShipm);
            //g.Prnt the  insurance cost  for each shipment
            Console.WriteLine("\n\n\n----Insurance Cost---\n");
            DeliveryReport.PrintInsurance((IInsurable)standardShipm);
            DeliveryReport.PrintInsurance((IInsurable)expressShipm);
            DeliveryReport.PrintInsurance((IInsurable)internationalShipm);



            Console.WriteLine("\n\n\n----Print Tracking Statuses && Insurance COst using array of interfaces ---\n");
            //h. store shipments Objects in Itrackable[] array and print their statuses 
            ITrackable[] trackableArr = [standardShipm, expressShipm, internationalShipm];
            foreach(ITrackable t in trackableArr)
            {
                Console.WriteLine(t.GetTrackingStatus());
            }


            //i . store shipments Objects in IInsurable[] array and print their cost  
            ITrackable[] insurableArr = [standardShipm, expressShipm, internationalShipm];
            foreach (IInsurable r in insurableArr)
            {
                Console.WriteLine ( $"{r.GetType().Name} Insurance {r.CalculateInsurance()}");
            }
            //l.Demonstrate Sealed Class & Sealed Method
            //Sealed class: No one (class) can inherit it.  ====> Sealed class (prevent inheritance)
            //sealed Method : when you point the method as sealed method, the derived class cannot override this method  even if it was pointed as virtual ===>Sealed Method (prevent override)



        }



        //========================ASSIGNMENT 9==============================

        static void RunAssignment9()
        {
            Console.WriteLine("\n========== Assignment 9 ==========");

            RunAssignment9Part1();

            // Part 2 
            RunAssignment9Part2();
        }


        static void RunAssignment9Part1()
        {
            Console.WriteLine("\nPart 1 - Q01");

            Console.WriteLine("""
        (A) copying object  reference:
        assign object vriable to another object copy the reference , so both will assign to same reference address .
        if you change one of them the other will be  affected.



        (B)  Assigning object to object create another object?
        No , both will  assign to same  object (copy the reference).

        (C) copying object: means  I want to copy data of this object to another object , and they will not  affect each of them.
        copying the reference : make them assign to same reference(refer to same object)
        """);

            Console.WriteLine("\nPart 1 - Q02");

            Console.WriteLine("""
        (A)  Shallow copy : copy the content of object except the entire objects(copy the reference of it's reference type members)

        (B)  Deep copy : copy the content of object s(copy all mutable reference type members.

        (C) they only their references will copy . so if you change of their data  ->  the copied object willbe  affected.

        (D) new independent objects  are created for the referenced data .  -> copy the ddata not the reference.

        (E) In the delivery address of the shipment , that the delivery address must not be affected , so you must here using a deep copy.


        
        """);
            Console.WriteLine("\nPart 1 - Q03");

            Console.WriteLine("""
        (A)  static field ->  belongs to the class & it's shared between all object . ex count variablle increase every object instantiation.

        (B)  static method -> it also  belong to the class , so you call it by class name you cann't use static method inside instance method.

        (C) static constructor ->initialise static fields , it executed once when the type is initialized ..

        (D) static class ->if you declare class static , you should declare it's member as static , a& it cann't be instantiated .

 
        
        """);
            Console.WriteLine("\nPart 1 - Q04");

            Console.WriteLine("""
        (A)  Extension methods : if you want to create methods for several datatypes for ex: int , string ,doublle .

        (B)  "this" keyword 

        (C) Inside a static class as a static method.

        (D)  No. It cannot directly access private members of the extended class.

 
        
        """);
            Console.WriteLine("\nPart 1 - Q05");

            Console.WriteLine("""
        (A)  A Partial Class is a class that can be divided into multiple files using the partial keyword.

        (B)  To organize code

        (C) A Partial Method is a method that can be declared in one part of a partial class and implemented in another part.

        (D)  the compiler removes the declaration and its calls.

 
        
        """);
        }
        static void RunAssignment9Part2()
        {
            DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");

            Shipment standard = new StandardShipment(
                "SH001", "Standard", 3, 56m,
                new DeliveryAddress("Cairo", "Marka", 54)
            );

            Shipment express = new ExpressShipment(
                "SH002", "Express", 2, 70m,
                new DeliveryAddress("Amman", "Swefieh", 10),700m
            );

            Shipment international = new InternationalShipment(
                "SH003", "International", 8, 100m,
                new DeliveryAddress("Giza", "Street 1", 20),80m ,"Italy"
            );

            Console.WriteLine("Total Shipments Created: " +
                Shipment.GetTotalShipmentsCreated());


            //object copying 
            DeliveryUtilities.PrintSystemTitle("Object Copying");

            Shipment assigned = standard;

            Console.WriteLine("Original Shipment: " + standard.TrackingCode);
            Console.WriteLine("Assigned Shipment: " + assigned.TrackingCode);

            Console.WriteLine(
                "Same Object: " + ReferenceEquals(standard, assigned)
            );

            //shallow copy 
            Shipment shallowCopy = standard.ShallowCopy();

            Console.WriteLine("\nShallow Copy");

            Console.WriteLine("Original Address: " + standard.Destination.City);
            Console.WriteLine("Copied Address: " + shallowCopy.Destination.City);

            Console.WriteLine("Changing copied shipment address...");

            shallowCopy.Destination.City = "GIZA";
            Console.WriteLine("Original Address: " + standard.Destination.City);
            Console.WriteLine("Copied Address: " + shallowCopy.Destination.City);

            Console.WriteLine(
                "Same Drelivery address: " + ReferenceEquals(standard.Destination, shallowCopy.Destination)
            );


            //shallow copy 
            Shipment deepCopy = standard.DeepCopy();
            Console.WriteLine("\nDeep Copy");

            Console.WriteLine("Original Address: " + standard.Destination.City);
            Console.WriteLine("Copied Address: " + deepCopy.Destination.City);

            Console.WriteLine("Changing copied shipment address...");

            deepCopy.Destination.City = "Alexandria ";
            Console.WriteLine("Original Address: " + standard.Destination.City);
            Console.WriteLine("Copied Address: " + deepCopy.Destination.City);

            Console.WriteLine(
                "Same Drelivery address: " + ReferenceEquals(standard.Destination, deepCopy.Destination)
            );

            //Extensions Methods
            DeliveryUtilities.PrintSystemTitle("Extensions Methods");
           Console.WriteLine( ShipmentExtensions.GetSummary(standard));
           Console.WriteLine( ShipmentExtensions.GetSummary(express));
           Console.WriteLine( ShipmentExtensions.GetSummary(international));
           
            Console.WriteLine($"{standard.TrackingCode } IS Delivered {ShipmentExtensions.IsDelivered(standard)}");
            Console.WriteLine($"{express.TrackingCode } IS Delivered {ShipmentExtensions.IsDelivered(express)}");
            Console.WriteLine($"{international.TrackingCode } IS Delivered {ShipmentExtensions.IsDelivered(international)}");

            //tracking status(partial)
            DeliveryUtilities.PrintSystemTitle("Tracking Status");

            express.UpdateTrackingStatus("Out For Delivery");

            DeliveryUtilities.PrintSystemTitle("Static Utilities");

            DeliveryUtilities.PrintSystemTitle("Delivery center");
            Console.WriteLine(
                "Total Shipments Created : " +
                Shipment.GetTotalShipmentsCreated()
            );
            DeliveryUtilities.PrintSystemTitle("Partial Method");

            international.UpdateTrackingStatus("Delivered");

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }
    }
}
