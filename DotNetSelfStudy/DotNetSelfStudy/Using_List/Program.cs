namespace Using_List
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>();

            names.Add("Amit");
            names.Add("Rahul");
            names.Add("Sneha");
            names.Add("Amit");

            Console.WriteLine("List Elements:");

            foreach (string name in names)
            {
                Console.WriteLine(name);
            }

            names.Remove("Rahul");

            Console.WriteLine("After Removing Rahul:");

            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
        }
    }
}
