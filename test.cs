using System;

namespace test
{
    class test1
    {
        static void Main(string[] args)
        {
            static int Add(int a, int b)
            {
                return a + b;
            }
            Print("Abdo");
        }
        
        static void Print(string fname)
        {
            Console.WriteLine($"Hello {fname}");
        }
    }
}