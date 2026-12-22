namespace Mthode_Using_New
{
    class Parent
    {
        public void Show()
        {
            Console.WriteLine("Parent Class Method");
        }
    }

    class Child : Parent
    {
        public new void Show()
        {
            Console.WriteLine("Child Class Method");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Parent p = new Parent();
            p.Show();

            Child c = new Child();
            c.Show();

            Parent obj = new Child();
            obj.Show();
        }
    }
}
