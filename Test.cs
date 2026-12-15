using System;

namespace Test
{
    class Program
    {
        static void Main(string[] args)
        {
            int rows = 8;
            for(int i = 1; i <= rows; i++)
            {
                Line(rows - i, 2 * i - 1);
                Console.WriteLine();
            }
            for(int i = rows -1; i >= 1; i--)
            {
                Line(rows - i, 2 * i - 1);
                Console.WriteLine();
            }
        }

        static void Line(int space, int stars)
        {
            for(int sp = 0; sp < space; sp++) Console.Write(" ");
            for(int st = 0; st < stars; st++) Console.Write("*");
        }
    }
}