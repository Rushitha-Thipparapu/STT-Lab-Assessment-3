using System;

namespace Task_2
{
    class Vehicle
    {
        protected int speed;
        protected int fuel;

        // Constructor
        public Vehicle(int s, int f)
        {
            speed = s;
            fuel = f;
        }

        // Virtual method to display vehicle information
        public virtual void ShowInfo()
        {
            Console.WriteLine($"Speed: {speed} km/h, Fuel: {fuel} liters");
        }

        // Virtual method to simulate driving
        public virtual void Drive()
        {
            fuel -= 5;
            Console.WriteLine("Vehicle is moving");
        }
    }

    // Derived class: Car
    class Car : Vehicle
    {
        private int passengers;

        // Constructor
        public Car(int s, int f, int p) : base(s, f)
        {
            passengers = p;
        }

        // Override Drive() method
        public override void Drive()
        {
            fuel -= 10;
            Console.WriteLine($"Car is moving with {passengers} passengers");
        }

        // Override ShowInfo() method
        public override void ShowInfo()
        {
            Console.WriteLine($"Speed: {speed} km/h, Fuel: {fuel} liters, Passengers: {passengers}");
        }
    }

    // Derived class: Truck
    class Truck : Vehicle
    {
        private int cargoWeight;

        // Constructor
        public Truck(int s, int f, int c) : base(s, f)
        {
            cargoWeight = c;
        }

        // Override Drive() method
        public override void Drive()
        {
            fuel -= 15;
            Console.WriteLine($"Truck is moving with {cargoWeight} kg of cargo");
        }

        // Override ShowInfo() method
        public override void ShowInfo()
        {
            Console.WriteLine($"Speed: {speed} km/h, Fuel: {fuel} liters, Cargo: {cargoWeight} kg");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Creating objects of each class
            Vehicle v = new Vehicle(60, 100);
            Car c = new Car(120, 80, 4);
            Truck t = new Truck(90, 120, 5000);

            // Storing objects in a Vehicle array 
            Vehicle[] vehicles = { v, c, t };

            // Loop through and call methods
            foreach (Vehicle obj in vehicles)
            {
                obj.Drive();
                obj.ShowInfo();
                Console.WriteLine();
            }
        }
    }
}
