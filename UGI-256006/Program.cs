using System;

namespace Task08_2
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите количество студентов в каждой группе (k): ");
            int k = int.Parse(Console.ReadLine());

            double sum1 = 0;
            Console.WriteLine("Возраст студентов первой группы:");
            for (int i = 1; i <= k; i++)
            {
                Console.Write("Студент " + i + ": ");
                sum1 += double.Parse(Console.ReadLine());
            }

            double sum2 = 0;
            Console.WriteLine("Возраст студентов второй группы:");
            for (int i = 1; i <= k; i++)
            {
                Console.Write("Студент " + i + ": ");
                sum2 += double.Parse(Console.ReadLine());
            }

            Console.WriteLine("Средний возраст первой группы: {0:F2}", sum1 / k);
            Console.WriteLine("Средний возраст второй группы: {0:F2}", sum2 / k);
            Console.ReadLine();
        }
    }
}
