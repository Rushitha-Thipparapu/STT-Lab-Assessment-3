using System;
namespace task_3
{
    internal class Program
    {
        // Function to calculate factorial
        static long CalculateFactorial(int number)
        {
            long factorial = 1;
            for (int i = 1; i <= number; i++)
                factorial *= i;

            return factorial;
        }
        static void Main()
        {
            // For loop: print numbers 1 to 10
            Console.WriteLine("Using for loop:");
            for (int i = 1; i <= 10; i++)
                Console.Write(i + " ");

            Console.WriteLine("\n\nUsing foreach loop:");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            foreach (int num in numbers)
                Console.Write(num + " ");

            Console.WriteLine("\n");

            // Do-while loop: keep asking for input until "exit"
            string input;
            do
            {
                Console.Write("\nEnter something (type 'exit' to stop): ");
                input = Console.ReadLine()?.ToLower();
            } while (input != "exit");

            // Factorial calculation
            Console.Write("\nEnter a number to find its factorial: ");
            int n = Convert.ToInt32(Console.ReadLine());

            long result = CalculateFactorial(n);
            Console.WriteLine($"Factorial of {n} is: {result}");

            Console.WriteLine("\nProgram completed successfully!");
        }
    }
}
