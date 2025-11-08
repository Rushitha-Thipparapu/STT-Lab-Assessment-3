using System;

namespace task_2
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Enter the first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter the second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double sum = num1 + num2;
            double difference = num1 - num2;
            double product = num1 * num2;
            double quotient = num2 != 0 ? num1 / num2 : double.NaN;

            Console.WriteLine($"\nAddition: {sum}");
            Console.WriteLine($"Subtraction: {difference}");
            Console.WriteLine($"Multiplication: {product}");
            Console.WriteLine($"Division: {quotient}");

            // Checking if the sum is even or odd (only for integer results)
            if (sum % 2 == 0)
                Console.WriteLine("\nThe sum is even.");
            else
                Console.WriteLine("\nThe sum is odd.");

            Console.WriteLine("\nProgram completed successfully!");
        }
    }
}

