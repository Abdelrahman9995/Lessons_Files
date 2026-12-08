using System;

namespace OverloadedMethod
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("What is Your Name: ");
            string guestname = Console.ReadLine();
            
            if(guestname == string.empty)
            {
                WelcomeGuest();
            }
            else
            {
                WelcomeGuest(guestname);
            }

        }

        public static void WelcomeGuest(string name)
        {
            Console.WriteLine($"Welcome {name} To Terminal");
        }

        public static void WelcomeGuest()
        {
            Console.WriteLine("How Can I Help You?");
        }
    }
}