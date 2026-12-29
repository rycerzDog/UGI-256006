using System;

namespace Task08_3
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите количество чисел n: ");
            int n = int.Parse(Console.ReadLine());

            Console.Write("Число 1: ");
            int prev = int.Parse(Console.ReadLine());
            int count = 1;
            int maxCount = 1;

            for (int i = 2; i <= n; i++)
            {
                Console.Write("Число " + i + ": ");
                int current = int.Parse(Console.ReadLine());

                if (current == prev)
                {
                    count++;
                }
                else
                {
                    count = 1;
                    prev = current;
                }

                if (count > maxCount)
                {
                    maxCount = count;
                }
            }

            Console.WriteLine("Максимальное количество подряд идущих одинаковых чисел: " + maxCount);
            Console.ReadLine();
        }
    }
}
