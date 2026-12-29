using System;

namespace Task10
{
    class Program
    {
        static void PrintMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write("{0,4}", matrix[i, j]);
                }
                Console.WriteLine();
            }
        }

        static bool HasDivisible(int[,] matrix, int divisor, out int row, out int col)
        {
            row = -1;
            col = -1;

            if (divisor == 0)
            {
                return false;
            }

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] % divisor == 0)
                    {
                        row = i;
                        col = j;
                        return true;
                    }
                }
            }

            return false;
        }

        static double[] ColumnEvenProducts(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double[] result = new double[cols];

            for (int j = 0; j < cols; j++)
            {
                double prod = 1;
                bool hasEven = false;

                for (int i = 0; i < rows; i++)
                {
                    if (matrix[i, j] % 2 == 0)
                    {
                        prod *= matrix[i, j];
                        hasEven = true;
                    }
                }

                if (hasEven)
                {
                    result[j] = prod;
                }
                else
                {
                    result[j] = -1;
                }
            }

            return result;
        }

        static void Main(string[] args)
        {
            Console.Write("Введите количество строк m (от 5 до 20): ");
            int m = int.Parse(Console.ReadLine());
            while (m < 5 || m > 20)
            {
                Console.Write("Ошибка! Введите m от 5 до 20: ");
                m = int.Parse(Console.ReadLine());
            }

            Console.Write("Введите количество столбцов n (от 5 до 20): ");
            int n = int.Parse(Console.ReadLine());
            while (n < 5 || n > 20)
            {
                Console.Write("Ошибка! Введите n от 5 до 20: ");
                n = int.Parse(Console.ReadLine());
            }

            int[,] matrix = new int[m, n];
            Random rand = new Random();

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = rand.Next(0, 100);
                }
            }

            Console.WriteLine("\nМассив:");
            PrintMatrix(matrix);

            Console.Write("\nВведите целое число (делитель, не равный 0): ");
            int divisor = int.Parse(Console.ReadLine());
            while (divisor == 0)
            {
                Console.Write("Ошибка! Делитель не должен быть равен 0. Введите снова: ");
                divisor = int.Parse(Console.ReadLine());
            }

            int row, col;
            if (HasDivisible(matrix, divisor, out row, out col))
            {
                Console.WriteLine("Найден элемент " + matrix[row, col] + " на позиции: строка " + row + ", столбец " + col);
            }
            else
            {
                Console.WriteLine("Такого элемента нет.");
            }

            Console.WriteLine("\nПроизведение четных элементов по столбцам:");
            double[] products = ColumnEvenProducts(matrix);

            for (int j = 0; j < products.Length; j++)
            {
                if (products[j] == -1)
                {
                    Console.WriteLine("Столбец " + j + ": четных элементов нет");
                }
                else
                {
                    Console.WriteLine("Столбец " + j + ": " + products[j]);
                }
            }

            Console.ReadLine();
        }
    }
}
