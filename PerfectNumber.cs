using System;

namespace perfect
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter First Number: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Enter Second Number: ");
            int num2 = int.Parse(Console.ReadLine());

            for(int n = num1; n <= num2; n++)
            {
                int sum = 0;
                for(int i = 1; i < n; i++)
                {
                    if(n % i == 0)
                    {
                        sum += i;
                    }

                    if(sum == n && n > 0)
                    {
                        Console.WriteLine($"{n} is a Perfect Number");
                    }
                    else
                    {
                        Console.WriteLine($"{n} is not a Perfect Number");
                    }
                }
            }
        }
    }
}