using System;

namespace Test
{
    static void Main(string[] args)
    {
        int days = int.Parse(Console.ReadLine());
        int months = int.Parse(Console.ReadLine());
        int years = 2000 + int.Parse(Console.ReadLine());

        int daysinmonths = {31,28,31,30,31,30,31,31,30,31,30,31};

        if( years % 4 == 0 && years % 100 != 0)
        {
            daysinmonths[i] = 29;
        }

        int julainday = days;
        for(int i = 1; i < months - 1; i++)
        {
            julainday += dayinmonths[i];
        }

        Console.Write($"Your Julain is {julainday}");
    }
}