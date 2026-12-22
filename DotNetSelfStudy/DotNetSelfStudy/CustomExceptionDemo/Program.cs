
using System;

namespace CustomExceptionDemo
{
    // Base custom exception
    public class CustomException : Exception
    {
        public CustomException(string message) : base(message)
        {
        }
    }

    // Payment Exception
    public class PaymentException : CustomException
    {
        public PaymentException(string message) : base(message)
        {
        }
    }

    // Inventory Exception
    public class InventoryException : CustomException
    {
        public InventoryException(string message) : base(message)
        {
        }
    }

    // Validation Exception
    public class ValidationException : CustomException
    {
        public ValidationException(string message) : base(message)
        {
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter your age:");
                int age = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter product quantity:");
                int quantity = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter payment amount:");
                double amount = Convert.ToDouble(Console.ReadLine());

                if (age < 18)
                    throw new ValidationException("User must be 18 or above.");

                if (quantity > 5)
                    throw new InventoryException("Only 5 products are available.");

                if (amount <= 0)
                    throw new PaymentException("Invalid payment amount.");

                Console.WriteLine("Order placed successfully!");
            }
            catch (CustomException ex)
            {
                Console.WriteLine("Custom Exception: " + ex.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter valid numeric values.");
            }

            Console.ReadLine();
        }
    }
}
