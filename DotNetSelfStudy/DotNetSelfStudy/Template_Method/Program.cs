using System;
namespace Template_Method
{
    abstract class Vehicle
    {
        // Template Method
        public void StartJourney()
        {
            StartEngine();
            Drive();
            StopEngine();
        }

        public void StartEngine()
        {
            Console.WriteLine("Engine Started");
        }

        public abstract void Drive();

        public void StopEngine()
        {
            Console.WriteLine("Engine Stopped");
        }
    }

    class Car : Vehicle
    {
        public override void Drive()
        {
            Console.WriteLine("Car is Driving");
        }
    }

    class Bike : Vehicle
    {
        public override void Drive()
        {
            Console.WriteLine("Bike is Driving");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Vehicle v = new Car();

            v.StartJourney();

            Console.WriteLine();

            Vehicle b = new Bike();

            b.StartJourney();
        }
    }
}
