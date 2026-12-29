using System;

namespace Task08_5
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите число: ");
            long num = long.Parse(Console.ReadLine());

            if (num <= 0)
            {
                Console.WriteLine("Число не является факториалом.");
            }
            else if (num == 1)
            {
                Console.WriteLine("Это факториал числа 0 или 1 (0! = 1 и 1! = 1).");
            }
            else
            {
                long fact = 1;
                int n = 1;

                while (fact < num && n < 20)
                {
                    n++;
                    fact *= n;
                }

                if (fact == num)
                {
                    Console.WriteLine("Число " + num + " является факториалом числа n = " + n);
                }
                else
                {
                    Console.WriteLine("Число не является факториалом.");
                }
            }

            Console.ReadLine();
        }
    }
}
