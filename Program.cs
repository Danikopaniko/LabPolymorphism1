using System;
using System.Collections.Generic;

namespace LabPolymorphism
{
    public interface IRefuelable
    {
        void Refill();
    }

    public abstract class Vehicle
    {
        public string Brand { get; set; }
        public double Speed { get; set; }

        protected Vehicle(string brand, double speed)
        {
            Brand = brand;
            Speed = speed;
        }

        public abstract void Move();
    }

    public class Car : Vehicle, IRefuelable
    {
        public Car(string brand, double speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"[Car] {Brand} їде по шосе зі швидкістю {Speed} км/год.");
        }

        public void Refill()
        {
            Console.WriteLine($"[Car] {Brand} заправлено бензином.");
        }
    }

    public class Bicycle : Vehicle
    {
        public Bicycle(string brand, double speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"[Bicycle] {Brand} рухається по велодоріжці зі швидкістю {Speed} км/год.");
        }
    }

    public class Airplane : Vehicle, IRefuelable
    {
        public Airplane(string brand, double speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"[Airplane] {Brand} летить у хмарах зі швидкістю {Speed} км/год.");
        }

        public void Refill()
        {
            Console.WriteLine($"[Airplane] {Brand} заправлено авіаційним гасом.");
        }
    }

    public abstract class Client
    {
        public string Name { get; set; }
        protected Client(string name) { Name = name; }
        public abstract double CalculateDiscount(double originalPrice);
    }

    public class NewGuest : Client
    {
        public NewGuest(string name) : base(name) { }
        public override double CalculateDiscount(double originalPrice) => originalPrice;
    }

    public class Regular : Client
    {
        public Regular(string name) : base(name) { }
        public override double CalculateDiscount(double originalPrice) => originalPrice * 0.95;
    }

    public class VIP : Client
    {
        public VIP(string name) : base(name) { }
        public override double CalculateDiscount(double originalPrice) => originalPrice * 0.85;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== ЗАВДАННЯ №1 ===");
            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Car("Audi R8", 250),
                new Bicycle("Giant", 25),
                new Airplane("Boeing 737", 850)
            };

            foreach (var vehicle in vehicles)
            {
                vehicle.Move();
                if (vehicle is IRefuelable refuelable) refuelable.Refill();
                Console.WriteLine();
            }

            Console.WriteLine("=== ЗАВДАННЯ №2 ===");
            double purchaseAmount = 1000.0;
            List<Client> clients = new List<Client>
            {
                new NewGuest("Олександр"),
                new Regular("Марія"),
                new VIP("Дмитро")
            };

            foreach (var client in clients)
            {
                double finalPrice = client.CalculateDiscount(purchaseAmount);
                Console.WriteLine($"Клієнт: {client.Name} ({client.GetType().Name}). До сплати: {finalPrice} грн.");
            }

            Console.ReadKey();
        }
    }
}