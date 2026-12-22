
using System;

namespace InnerExceptionDemo
{
    // Custom exception
    public class BankingException : Exception
    {
        public BankingException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    class Program
    {
        static void ValidateAmount(string input)
        {
            try
            {
                double amount = Convert.ToDouble(input);

                if (amount <= 0)
                    throw new ArgumentException("Amount must be positive.");

                Console.WriteLine("Valid amount: " + amount);
            }
            catch (Exception ex)
            {
                // Wrap original exception
                throw new BankingException(
                    "Bank transaction failed due to invalid amount.", ex);
            }
        }

        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter transaction amount:");

                string input = Console.ReadLine();

                ValidateAmount(input);
            }
            catch (BankingException ex)
            {
                Console.WriteLine("\nOuter Exception:");
                Console.WriteLine(ex.Message);

                Console.WriteLine("\nInner Exception:");
                Console.WriteLine(ex.InnerException.Message);

                Console.WriteLine("\nOriginal Exception Type:");
                Console.WriteLine(ex.InnerException.GetType().Name);
            }

            Console.ReadLine();
        }
    }
}
