using System;

namespace Task08_4
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите натуральное число (все цифры различны): ");
            long num = long.Parse(Console.ReadLine());

            int pos = 0;
            long maxDigit = -1;
            int maxPos = 0;

            while (num > 0)
            {
                long digit = num % 10;
                pos++;

                if (digit > maxDigit)
                {
                    maxDigit = digit;
                    maxPos = pos;
                }

                num /= 10;
            }

            Console.WriteLine("Максимальная цифра: " + maxDigit);
            Console.WriteLine("Порядковый номер справа налево: " + maxPos);
            Console.ReadLine();
        }
    }
}
