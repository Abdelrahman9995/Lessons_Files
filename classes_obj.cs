using System;

namespace CreateClass
{
    class Program
    {
        static void Main(string[] args)
        {
            Person personone = new Person();
            personone.Firstname
        }

        class Person
        {
            //Variable
            string firstname;
            string lastname;

            //properties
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
        }
    }
}