namespace Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> students =
             new Dictionary<int, string>();

            students.Add(1, "Amit");
            students.Add(2, "Rahul");
            students.Add(3, "Sneha");

            Console.WriteLine("Dictionary Elements:");

            foreach (var item in students)
            {
                Console.WriteLine(
                    item.Key + " : " + item.Value);
            }

            Console.WriteLine("Student with ID 2: "
                + students[2]);
        }
    }
}
