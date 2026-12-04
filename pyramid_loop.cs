using System;

namespace pyramid_loop
{
    class Program
    {
        static void Main(string[] args)
        {
            int stars_removal = 1;
            for(int row = 1; row <= 6; row++)
            {
                for(int sp = 1; sp <= row; sp++)
                {
                    Console.Write(" ");   
                }
                for (int col = 10; col >= stars_removal; col--)
                {
                    Console.Write("*");
                    stars_removal++;
                }
                Console.Write("\n");
            }
        }
    }
}