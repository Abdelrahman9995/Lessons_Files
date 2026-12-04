using System;

namespace pyramid_loop
{
    class Program
    {
        static void Main(string[] args)
        {
            int st_add = 1;
            for(int row = 1; row <= 6; row++)
            {
                for(int sp = 4; sp >= row; sp--)
                {
                    Console.Write(" ");
                }
                for(int st = 10; st <= st_add; st++)
                {
                    Console.Write("*");
                    st_add += 2;
                }
                Console.WriteLine();
            }
        }
    }
}