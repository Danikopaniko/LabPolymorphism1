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

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Car("Audi R8", 250),
                new Bicycle("Giant", 25),
                new Airplane("Boeing 737", 850)
            };

            foreach (var vehicle in vehicles)
            {
                vehicle.Move();
                if (vehicle is IRefuelable refuelable)
                {
                    refuelable.Refill();
                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}