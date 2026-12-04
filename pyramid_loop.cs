using System;

namespace pyramid_loop
{
    class Program
    {
        static void Main(string[] args)
        {
            for(int row = 1; row <= 6; row++)
            {
                int str = 1;
                for(int sp = 1; sp <= row; sp++)
                {
                    Console.Write(" ");   
                }
                for (int st = 10; st >= str; st--)
                {
                    Console.Write("*");
                    str++;
                }
                Console.Write("\n");
            }
        }
    }
}