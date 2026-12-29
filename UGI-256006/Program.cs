using System;

namespace Task07_3
{
    class Program
    {
        static bool DecodePosition(string pos, out int col, out int row)
        {
            col = 0;
            row = 0;

            if (pos.Length != 2)
            {
                return false;
            }

            pos = pos.ToLower();
            char letter = pos[0];
            char digit = pos[1];

            if (letter >= 'a' && letter <= 'h' && digit >= '1' && digit <= '8')
            {
                col = letter - 'a' + 1;
                row = digit - '0';
                return true;
            }

            return false;
        }

        static bool RookBeats(int x1, int y1, int x2, int y2)
        {
            if (x1 == x2 && y1 == y2)
            {
                return false;
            }

            return x1 == x2 || y1 == y2;
        }

        static bool BishopBeats(int x1, int y1, int x2, int y2)
        {
            if (x1 == x2 && y1 == y2)
            {
                return false;
            }

            return Math.Abs(x1 - x2) == Math.Abs(y1 - y2);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Белая фигура — ладья, черная фигура — слон.");
            Console.Write("Введите позицию белой ладьи (например, a1): ");
            string whitePos = Console.ReadLine();
            Console.Write("Введите позицию черного слона (например, d4): ");
            string blackPos = Console.ReadLine();

            int x1, y1, x2, y2;
            bool ok1 = DecodePosition(whitePos, out x1, out y1);
            bool ok2 = DecodePosition(blackPos, out x2, out y2);

            if (!ok1 || !ok2)
            {
                Console.WriteLine("Ошибка: некорректная позиция фигуры.");
            }
            else if (x1 == x2 && y1 == y2)
            {
                Console.WriteLine("Ошибка: позиции фигур не должны совпадать.");
            }
            else if (RookBeats(x1, y1, x2, y2))
            {
                Console.WriteLine("Черный слон находится под боем белой ладьи.");
            }
            else if (BishopBeats(x2, y2, x1, y1))
            {
                Console.WriteLine("Белая ладья находится под боем черного слона.");
            }
            else
            {
                Console.WriteLine("Ни одна из фигур не находится под боем другой.");
            }

            Console.ReadLine();
        }
    }
}
