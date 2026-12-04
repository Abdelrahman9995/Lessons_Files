using System;

namespace pyramid_loop
{
    class Program
    {
        static void Main(string[] args)
        {
            for(int row = 1; row <= 5; row++)
            {
                for(int sp = 1; sp <= row; sp++)
                {
                    Console.Write(" ");   
                }
                for (int col = 1; col <= sp; col++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}