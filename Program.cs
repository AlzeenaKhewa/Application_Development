using System;

namespace Workshop5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TASK 1
            Console.WriteLine("Task 1: Encapsulation & Properties");
            BankAccount acc = new BankAccount("ACC003", 6000);
            Console.WriteLine("Account Number: " + acc.AccountNumber);
            acc.Deposit(1500);
            acc.Withdraw(500);
            Console.WriteLine("Remaining Balance: " + acc.Balance);


            // TASK 2
            Console.WriteLine("\nTask 2: Inheritance");
            Car car = new Car { Brand = "Toyota", Speed = 120, Seats = 5 };
            Motorcycle mc = new Motorcycle { Brand = "Honda", Speed = 90, HasCarrier = true };
            car.Start();
            car.DisplayInfo();
            mc.Start();
            mc.DisplayInfo();


            // TASK 3A
            Console.WriteLine("\nTask 3A: Method Overloading");
            Printer p = new Printer();
            p.Print("Hello");
            p.Print(10);
            p.Print("Repeat", 3);


            // TASK 3B
            Console.WriteLine("\nTask 3B: Method Overriding");
            NepaliTeacher nt = new NepaliTeacher();
            EnglishTeacher et = new EnglishTeacher();
            nt.Teaching();
            nt.SalaryInfo();
            et.Teaching();
            et.SalaryInfo();


            // TASK 4
            Console.WriteLine("\nTask 4: Abstraction");
            AbsCar ac = new AbsCar();
            AbsBike ab = new AbsBike();
            ac.Display();
            ac.StartEngine();
            ab.Display();
            ab.StartEngine();


            // TASK 5
            Console.WriteLine("\nTask 5: Interfaces & Lists");
            ElectronicsStore store = new ElectronicsStore();
            store.AddDevice(new Laptop("Dell", 135000));
            store.AddDevice(new Smartphone("Samsung", 60000));
            store.ShowAllDeviceDetails();
        }
    }
}