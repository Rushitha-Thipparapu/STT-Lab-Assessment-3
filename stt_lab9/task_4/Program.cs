using System;
namespace task_4
{
    internal class Program
    {
        // Bubble Sort
        static void BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
                for (int j = 0; j < arr.Length - i - 1; j++)
                    if (arr[j] > arr[j + 1])
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]); // tuple swap
        }

        // Convert 2D array to 1D
        static void Convert2DTo1D(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int[] rowMajor = new int[rows * cols];
            int[] colMajor = new int[rows * cols];

            int index = 0;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    rowMajor[index++] = matrix[i, j];

            index = 0;
            for (int j = 0; j < cols; j++)
                for (int i = 0; i < rows; i++)
                    colMajor[index++] = matrix[i, j];

            Console.WriteLine("\n1-D Array (Row Major Order): " + string.Join(" ", rowMajor));
            Console.WriteLine("1-D Array (Column Major Order): " + string.Join(" ", colMajor));
        }

        // Matrix Multiplication
        static void MatrixMultiply(int[,] A, int[,] B, int[,] C)
        {
            int rowsA = A.GetLength(0);
            int colsA = A.GetLength(1);
            int colsB = B.GetLength(1);

            for (int i = 0; i < rowsA; i++)
                for (int j = 0; j < colsB; j++)
                {
                    C[i, j] = 0;
                    for (int k = 0; k < colsA; k++)
                        C[i, j] += A[i, k] * B[k, j];
                }
        }

        static void Main()
        {
            // Part 1: Bubble Sort
            int[] arr = { 5, 2, 9, 1, 6 };
            Console.WriteLine("Original Array: " + string.Join(" ", arr));
            BubbleSort(arr);
            Console.WriteLine("Sorted Array (Bubble Sort): " + string.Join(" ", arr));

            // Part 2: 2D to 1D Conversion
            int[,] matrix = {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };

            Console.WriteLine("\n2D Array:");
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                    Console.Write(matrix[i, j] + " ");
                Console.WriteLine();
            }

            Convert2DTo1D(matrix);

            // Part 3: Matrix Multiplication
            int[,] A = {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };

            int[,] B = {
                { 7, 8 },
                { 9, 10 },
                { 11, 12 }
            };

            int[,] C = new int[2, 2];
            MatrixMultiply(A, B, C);

            Console.WriteLine("\nResultant Matrix (A x B):");
            for (int i = 0; i < C.GetLength(0); i++)
            {
                for (int j = 0; j < C.GetLength(1); j++)
                    Console.Write(C[i, j] + " ");
                Console.WriteLine();
            }

            Console.WriteLine("\nProgram completed successfully!");
        }
    }
}
