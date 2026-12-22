namespace HashSet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HashSet<int> numbers = new HashSet<int>();

            numbers.Add(10);
            numbers.Add(20);
            numbers.Add(30);
            numbers.Add(20);

            Console.WriteLine("HashSet Elements:");

            foreach (int num in numbers)
            {
                Console.WriteLine(num);
            }

            Console.WriteLine("Contains 20: "
                + numbers.Contains(20));

            numbers.Remove(10);

            Console.WriteLine("After Removing 10:");

            foreach (int num in numbers)
            {
                Console.WriteLine(num);
            }
        }
    }
}
