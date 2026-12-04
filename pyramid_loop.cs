using System;

namespace pyramid_loop
{
    class Program
    {
        static void Main(string[] args)
        {
            for(int row = 1; row <= 6; row++)
            {
                for(int sp = 5; sp >= row; sp--)
                {
                    Console.Write(" ");
                }
                for(int st = 0; st <= (row * 2 -1); st++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}