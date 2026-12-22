namespace Generic_IComparer
{
    class Student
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
    }

    // Custom Comparer
    class MarksComparer : IComparer<Student>
    {
        public int Compare(Student x, Student y)
        {
            return y.Marks.CompareTo(x.Marks);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
        {
            new Student(1, "Amit", 75),
            new Student(2, "Rahul", 90),
            new Student(3, "Sneha", 60)
        };

            students.Sort(new MarksComparer());

            Console.WriteLine("Students Sorted by Marks:");

            foreach (Student s in students)
            {
                Console.WriteLine(
                    s.Id + " " + s.Name + " " + s.Marks);
            }
        }
    }
}
