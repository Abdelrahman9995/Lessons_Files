using System;

namespace CreateClass
{
    class Program
    {
        static void Main(string[] args)
        {
            Person personone = new Person();
            personone.FirstName = "Ahmed";
            personone.LastName = "Mohamed";
            personone.Add(1,2);

            Console.WriteLine(personone.FirstName);
            Console.WriteLine(personone.LastName);

            Person persontwo = new Person("Abdo", "Mohmaed");

            Console.WriteLine(persontwo.FirstName);
            Console.WriteLine(persontwo.LastName);
        }

        class Person
        {

            //Variable

            string firstname;
            string lastname;


            //Properties

            public string FirstName
            {
                get { return firstname; }
                set { firstname = value; }
            }

            public string LastName
            {
                get { return lastname; }
                set { lastname = value; }
            }

            //Method
            public void Add(int x, int y)
            {
                Console.WriteLine($"The Sum Num is {x + y}");
            }

            //Constructor
            public Person()
            {
                Console.WriteLine("Constructor is Called");
            }

            public Person(string FFirstName, string LLastName)
            {
                firstName = FFirstname;
                lastName = LLastname;
            }
        }
    }
}