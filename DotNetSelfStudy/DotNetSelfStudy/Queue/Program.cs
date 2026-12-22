namespace Queue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> queue = new Queue<string>();

            queue.Enqueue("Amit");
            queue.Enqueue("Rahul");
            queue.Enqueue("Sneha");

            Console.WriteLine("Queue Elements:");

            foreach (string name in queue)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine("Removed: " + queue.Dequeue());

            Console.WriteLine("After Dequeue:");

            foreach (string name in queue)
            {
                Console.WriteLine(name);
            }
        }
    }
}
