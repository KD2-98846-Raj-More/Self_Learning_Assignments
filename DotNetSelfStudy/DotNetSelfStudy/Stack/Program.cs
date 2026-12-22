namespace Stack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> stack = new Stack<string>();

            stack.Push("Amit");
            stack.Push("Rahul");
            stack.Push("Sneha");

            Console.WriteLine("Stack Elements:");

            foreach (string name in stack)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine("Removed: " + stack.Pop());

            Console.WriteLine("After Pop:");

            foreach (string name in stack)
            {
                Console.WriteLine(name);
            }
        }
    }
}
