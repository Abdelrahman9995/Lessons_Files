using System;

namespace OverloadedMethod
{
    class Program
    {
        static void Main(string[] args)
        {
            string guestname = "";
            Console.Write("What is Your Name: ");
            guestname = Console.ReadLine();
            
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