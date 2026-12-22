using System;

namespace _MethodOverriding
{
    class Animal
    {
        public virtual void Sound()
        {
            Console.WriteLine("Animal makes sound");
        }
    }

    class Dog : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Dog barks");
        }
    }

    class Cat : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Cat meows");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Animal a;

            a = new Dog();
            a.Sound();

            a = new Cat();
            a.Sound();

            a = new Animal();
            a.Sound();
        }
    }
}
