using System;

namespace Task_1
{
    class Program
    {
        // Private data field
        private int data;

        // Static counter to track active objects
        private static int counter = 0;

        // Constructor
        public Program()
        {
            counter++;
            Console.WriteLine($"Constructor Called. Active Objects: {counter}");
        }

        // Destructor (called by the Garbage Collector)
        ~Program()
        {
            counter--;
            Console.WriteLine($"Object Destroyed. Active Objects: {counter}");
        }

        // Method to set data
        public void SetData(int x)
        {
            data = x;
        }

        // Method to display data
        public void ShowData()
        {
            Console.WriteLine($"Data = {data}");
        }

        // Main method
        static void Main(string[] args)
        {
            // Dynamically creating objects
            Program obj1 = new Program();
            Program obj2 = new Program();
            Program obj3 = new Program();

            // Setting data values
            obj1.SetData(10);
            obj2.SetData(20);
            obj3.SetData(30);

            // Displaying data values
            Console.WriteLine("\n Displaying Data ");
            obj1.ShowData();
            obj2.ShowData();
            obj3.ShowData();

            Console.WriteLine("\nEnd of Main method reached. Waiting for destructors");
        }
    }
}
