using System;

namespace OptionalPara
{
    class Program
    {
        static void Main(string[] args)
        {
            DisplayStats();
        }

        public static void DisplayStats(int score = 0, int play = 0)
        {
            Console.WriteLine(score);
            Console.WriteLine(play);
        }
    }

}