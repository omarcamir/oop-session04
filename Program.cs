using oop_session03;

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
            // - 




            //b) When would you choose an Interface instead of an Abstract Class?


            // Answer: 
            // 



            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?


            // Answer: 
            // 





            #endregion


            Console.WriteLine("\n Part 02 : Practical Questions");


            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, new DeliveryAddress()
            );

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, new DeliveryAddress(), 30
            );

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, new DeliveryAddress(), "Germany", 100
            );


            DeliveryCenter center = new DeliveryCenter("Main Center");


            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);



            Shipment[] shipments =
            {
                standard,
                express,
                international
            };

            foreach (Shipment shipment in shipments)
            {
                Console.WriteLine("\n=====================");
                shipment.PrintShipment();
            }


            Console.WriteLine("\n=========");

            standard.WeightUpdate(5);

            standard.PrintShipment();

            Console.WriteLine("\n=========");

            standard.WeightUpdate(5, 0.5m);
            standard.PrintShipment();

            Console.WriteLine("\n=========");

            PriorityInternationalShipment priority =
            new PriorityInternationalShipment(
                "SH004",
                "Camera",
                4,
                100,
                new DeliveryAddress(),
                "France",
                50
            );

            priority.GenerateCustomsReport();


        }
    }
}

