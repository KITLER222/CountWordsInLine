using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountWordsInLine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите строку");
            string line = Console.ReadLine();

            int result = CountWords(line);
            Console.WriteLine(result);
        }

        public static int CountWords(string s)
        {
            int count = 0;
            bool inWord = false;

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c != ' ' && !inWord)
                {
                    inWord = true;
                    count++;
                }
                else if (c == ' ' && inWord)
                {
                    inWord = false;
                } 
            }
            return count;
        }
    }
}
