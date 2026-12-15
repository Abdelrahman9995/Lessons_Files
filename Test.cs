using System;

namespace Test
{
    class Program
    {
        static void Main(string[] args)
        {
            int sum = 0;
            for(int k = 1; k <= 5; k++)
            {
                for(int n = 1; n <= 4; n++)
                {
                    sum += k * n;
                }    
            }
            Console.WriteLine($"The sum of the series is: {sum}");
        }
        
    }
}