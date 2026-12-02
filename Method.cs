using System;

namespace Method
{
    class test1
    {
        static void Main(string[] args)
        {
            int sum = Add(5,5);
            Console.WriteLine(sum);
        }
        static int Add(int x, int y)
        {
            return x + y;
        }
    }
}