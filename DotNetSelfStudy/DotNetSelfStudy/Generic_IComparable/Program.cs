namespace Generic_IComparable
{
    class Student : IComparable<Student>
    {
        public int Id;
        public string Name;
        public int Marks;

        public Student(int id, string name, int marks)
        {
            Id = id;
            Name = name;
            Marks = marks;
        }

        public int CompareTo(Student other)
        {
            return this.Marks.CompareTo(other.Marks);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            Student[] students =
            {
            new Student(1, "Amit", 75),
            new Student(2, "Rahul", 90),
            new Student(3, "Sneha", 60)
        };

            Array.Sort(students);

            Console.WriteLine("Students Sorted by Marks:");

            foreach (Student s in students)
            {
                Console.WriteLine(
                    s.Id + " " + s.Name + " " + s.Marks);
            }
        }
    }
}
