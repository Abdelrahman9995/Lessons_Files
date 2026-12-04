using System;

namespace pyramid_loop
{
    class Program
    {
        static void Main(string[] args)
        {
            for(int row = 0; row <= 5; row++)
            {
                for(int sp = 4; sp >= row; sp--)
                {
                    Console.Write(" ");
                }
                for(int st = 0; st <= row; st += 2)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}