using System;

namespace SelPara
{
    class Program
    {
        static void Main(string[] args)
        {
            DisplayStats(play: 1, score: 10);
        }

        public static void DisplayStats(int score = 0, int play = 0)
        {
            Console.WriteLine(score);
            Console.WriteLine(play);
        }
    }

}