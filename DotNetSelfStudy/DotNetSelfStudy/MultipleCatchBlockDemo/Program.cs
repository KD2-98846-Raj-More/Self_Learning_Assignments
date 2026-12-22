
using System;

namespace MultipleCatchDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter first number:");
                int a = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter second number:");
                int b = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter array index:");
                int index = Convert.ToInt32(Console.ReadLine());

                int[] numbers = { 10, 20, 30 };

                Console.WriteLine("Division: " + (a / b));

                Console.WriteLine("Array value: " + numbers[index]);
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Format Error: " + ex.Message);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Division Error: " + ex.Message);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("Array Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("General Error: " + ex.Message);
            }

            Console.WriteLine("Program completed.");

            Console.ReadLine();
        }
    }
}
