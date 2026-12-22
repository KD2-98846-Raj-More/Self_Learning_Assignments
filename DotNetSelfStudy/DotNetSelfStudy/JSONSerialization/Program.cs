
using System;
using System.IO;
using System.Text.Json;

namespace JSONSerialization
{
    public class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp()
            {
                Id = 101,
                Name = "Ketan",
                Salary = 30000
            };

            string json = JsonSerializer.Serialize(emp);

            Console.WriteLine("Serialized JSON:");
            Console.WriteLine(json);

            File.WriteAllText("emp.json", json);

            string data = File.ReadAllText("emp.json");

            Emp obj = JsonSerializer.Deserialize<Emp>(data);

            Console.WriteLine("\nDeserialized Object:");
            Console.WriteLine("Id: " + obj.Id);
            Console.WriteLine("Name: " + obj.Name);
            Console.WriteLine("Salary: " + obj.Salary);
        }
    }
}
