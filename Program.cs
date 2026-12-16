using AssignmentS004OOP.Delivery;
using AssignmentS004OOP.Interface;
using AssignmentS004OOP.Shipments;

namespace Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("OOP 04 – Smart Delivery Management");

            //Console.WriteLine("\n Part 01 : Theoretical Questions");

            #region Q1 Abstraction
            //Console.WriteLine("\nQ1 Abstraction");


            // a) What is Abstraction in Object-Oriented Programming?

            // Answer: 
            // it's a way to hide data which in no need to deal with outside World
            // and it shows the Guidlines which we will work with



            //b) Why is abstraction considered one of the four pillars of OOP?

            // Answer:
            // becaue
            // - it reduces complexity
            // - improve maintainability
            // - enhance security by hiding the senstive data 
            // - it supports reusability 





            #endregion
            #region Q2 Abstract Classes vs. Interfaces
            //Console.WriteLine("\nQ2 Abstract Classes vs. Interfaces");


            // a) What is the difference between an Abstract Class and an Interface?

            // Answer: 
            // -  Abstract Class:
            //      .can contain abstract or Implemented [methods, properties,class ]
            //      .you can use the method or property you need
            //      .can contain constructor

            // - interface:
            //      .cannot contain Implemented 
            //      .you have to use all members because it's a contract
            //      .can't contain constructor




            //b) When would you choose an Interface instead of an Abstract Class?


            // Answer: 
            // choose an Interface when you need to force all developers to use all its members



            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?


            // Answer:
            // no, class can only inherit from only one abstract class (single inheritence)
            // yes, class can implement multiple interfaces





            #endregion


            Console.WriteLine("\n Part 02 : Practical Questions");

            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir", 123);
            DeliveryAddress address2 = new DeliveryAddress("Giza", "Pyramids", 456);
            DeliveryAddress address3 = new DeliveryAddress("Munichen", "Munichen Bridge", 789);


            StandardShipment standard = new StandardShipment("SH001", "Standard Shipment Item", 10m, 45, address1);

            ExpressShipment express = new ExpressShipment("SH002", "Laptop", 6, 40, address2, 30m);

            InternationalShipment international = new InternationalShipment("SH003", "Watch", 10, 200, address3, "Germany", 10);


            DeliveryCenter center = new DeliveryCenter("Main Center");
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();
            Console.WriteLine("\n============");
            center.PrintTrackingStatuses();
            Console.WriteLine("\n============");

            IInsurable[] shipments = [
                standard,
                express,
                international
                ];
            foreach (var item in shipments)
            {
                DeliveryReport.PrintInsurance(item);

            }
            Console.WriteLine("\n============");

            ITrackable[] allShipments = [
                standard,
                express,
                international
                ];
            foreach (var item in allShipments)
            {
                DeliveryReport.PrintShipment(item);

            }

        }
    }
}

