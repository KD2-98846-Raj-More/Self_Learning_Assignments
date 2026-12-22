namespace Singleton_Pattrn
{
    class Singleton
    {
        private static readonly Lazy<Singleton> instance =
            new Lazy<Singleton>(() => new Singleton());

        private Singleton()
        {
            Console.WriteLine("Singleton Object Created");
        }

        public static Singleton GetInstance()
        {
            return instance.Value;
        }

        public void Display()
        {
            Console.WriteLine("Singleton Pattern Working");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Singleton s1 = Singleton.GetInstance();
            Singleton s2 = Singleton.GetInstance();

            s1.Display();

            if (s1 == s2)
            {
                Console.WriteLine("Both objects are same");
            }
            else
            {
                Console.WriteLine("Different objects");
            }
        }
    }
}
