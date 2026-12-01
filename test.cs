using System;

namespace test
{
    class test1
    {
        static void Main(string[] args)
        {
            Print();
        }
        
        static void Print(string fname)
        {
            Console.WriteLine($"Hello {fname}");
        }
    }
}