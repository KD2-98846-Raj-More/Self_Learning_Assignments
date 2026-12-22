
using System;
namespace _Static_Ctor_Inst_Ctor
{

    class Student
    {
        // Static Constructor
        static Student()
        {
            Console.WriteLine("Static Constructor Called");
        }

        // Instance Constructor
        public Student()
        {
            Console.WriteLine("Instance Constructor Called");
        }

        public void Display()
        {
            Console.WriteLine("Student Details");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();
            s1.Display();

            Student s2 = new Student();
            s2.Display();
        }
    }
}
