using System;

namespace Task09
{
    class Program
    {
        static void PrintWords(string[] words)
        {
            for (int i = 0; i < words.Length; i++)
            {
                Console.WriteLine(words[i]);
            }
        }

        static void CapitalizeFirstLetters(string[] words)
        {
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                {
                    words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);
                }
            }
        }

        static double AverageWordLength(string[] words)
        {
            if (words.Length == 0)
            {
                return 0;
            }

            int sum = 0;
            for (int i = 0; i < words.Length; i++)
            {
                sum += words[i].Length;
            }

            return (double)sum / words.Length;
        }

        static string[] ReverseWords(string[] words)
        {
            string[] result = new string[words.Length];

            for (int i = 0; i < words.Length; i++)
            {
                string rev = "";
                for (int j = words[i].Length - 1; j >= 0; j--)
                {
                    rev += words[i][j];
                }
                result[i] = rev;
            }

            return result;
        }

        static void Main(string[] args)
        {
            Console.Write("Введите текст в одну строку: ");
            string text = Console.ReadLine();

            char[] separators = { ' ', ',', '.', '!', '?', ':', ';', '-', '(', ')', '"' };
            string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("\n1. Слова текста:");
            PrintWords(words);

            CapitalizeFirstLetters(words);
            Console.WriteLine("\n2. Слова с заглавной первой буквой:");
            PrintWords(words);

            double avg = AverageWordLength(words);
            Console.WriteLine("\n3. Средняя длина слова: {0:F2}", avg);

            string[] reversed = ReverseWords(words);
            Console.WriteLine("\n4. Слова с обратным порядком символов:");
            PrintWords(reversed);

            Console.ReadLine();
        }
    }
}
