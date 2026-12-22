
using System;
using System.IO;

namespace FileLoggingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = "log.txt";

            using (StreamWriter sw = new StreamWriter(path, true))
            {
                sw.WriteLine("Application Started");
                sw.WriteLine("User Logged In");
                sw.WriteLine("Data Saved Successfully");
                sw.WriteLine("Application Ended");
            }

            Console.WriteLine("Log messages written successfully!");

            Console.WriteLine("\nLog File Content:\n");

            string data = File.ReadAllText(path);

            Console.WriteLine(data);
        }
    }
}
