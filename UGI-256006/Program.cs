using System;

namespace Task07_2
{
    class Program
    {
        static bool IsInArea(double x, double y)
        {
            return x >= -1 && x <= 1.5 && y >= -0.5 && y <= 2;
        }

        static void Main(string[] args)
        {
            Console.Write("Введите координату x: ");
            double x = double.Parse(Console.ReadLine());
            Console.Write("Введите координату y: ");
            double y = double.Parse(Console.ReadLine());

            bool result = IsInArea(x, y);
            Console.WriteLine("Точка принадлежит области: " + result);

            Console.ReadLine();
        }
    }
}
