using System;

namespace prime
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number to check if it is Prime or not: ");
            int num = int.Parse(Console.ReadLine());
            bool isPrime = true;

            if (num < 2)
            {
                isPrime = false;
            }

            for(int i = 2; i < num; i++)
            {
                if(num % i == 0)
                {
                    isPrime = false;
                }
            }

            if(isPrime)
            {
                Console.WriteLine($"{num} is a Prime Number");
            }
            else
            {
                Console.WriteLine($"{num} is not a Prime Number");
            }
        }
    }
}