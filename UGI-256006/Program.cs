using System;

namespace Task08_6
{
    class Program
    {
        static void Main()
        {
            int count = 0;

            for (int i = 100; i <= 999; i++)
            {
                int a = i / 100;
                int b = (i / 10) % 10;
                int c = i % 10;

                if (a != b && a != c && b != c)
                {
                    Console.Write(i + " ");
                    count++;

                    if (count % 15 == 0)
                    {
                        Console.WriteLine();
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine("Всего чисел: " + count);
            Console.ReadLine();
        }
    }
}
