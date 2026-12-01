using System;

namespace test
{
    class test1
    {
        static void Main(string[] args)
        {
            int sum = Add(5,5);
            Console.WriteLine(sum);
        }
        
        static void Print(string fname)
        {
            Console.WriteLine($"Hello {fname}");
        }

        static int Add(int x, int y)
        {
            return x + y;
        }
    }
}