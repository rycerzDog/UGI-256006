using System;

namespace Task08_1
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите n: ");
            int n = int.Parse(Console.ReadLine());

            double sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += Math.Sqrt(i);
            }

            Console.WriteLine("Сумма квадратных корней: {0:F4}", sum);
            Console.ReadLine();
        }
    }
}
