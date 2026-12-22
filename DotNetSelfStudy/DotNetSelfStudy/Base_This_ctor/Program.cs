using System;
namespace Base_This_ctor
{

    class Person
    {
        public Person()
        {
            Console.WriteLine("Person Default Constructor");
        }
    }

    class Student : Person
    {
        public Student() : this(101)
        {
            Console.WriteLine("Student Default Constructor");
        }

        public Student(int id) : base()
        {
            Console.WriteLine("Student Parameterized Constructor");
            Console.WriteLine("Student ID: " + id);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student();
        }
    }
}
