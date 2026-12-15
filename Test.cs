using System;

namespace Test
{
    class Program
    {
        static void Main(string[] args)
        {
            int count = int.Parse(Console.ReadLine());
            int a = 0;
            int b = 1;

            for(int i = 1; i <= count; i++)
            {
                Console.Write(a + " ");
                int next = a + b;
                a = b;
                b = next;
            }   
        }
    }
}