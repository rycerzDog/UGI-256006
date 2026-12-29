using System;

namespace Task07_1
{
    class Program
    {
        static bool CheckNumbers(int m, int n)
        {
            return m > 10 && n > 10;
        }

        static void Main(string[] args)
        {
            Console.Write("Введите число m: ");
            int m = int.Parse(Console.ReadLine());
            Console.Write("Введите число n: ");
            int n = int.Parse(Console.ReadLine());

            bool result = CheckNumbers(m, n);
            Console.WriteLine("Каждое из чисел больше 10: " + result);

            Console.ReadLine();
        }
    }
}
