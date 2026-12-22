namespace Cart_Shopping
{

    class Product
    {
        public int Id;
        public string Name;
        public double Price;

        public Product(int id, string name, double price)
        {
            Id = id;
            Name = name;
            Price = price;
        }
    }

    class ShoppingCart
    {
        List<Product> cart = new List<Product>();

        public void AddProduct(Product p)
        {
            cart.Add(p);
            Console.WriteLine(p.Name + " added to cart");
        }

        public void RemoveProduct(int id)
        {
            Product p = cart.Find(x => x.Id == id);

            if (p != null)
            {
                cart.Remove(p);
                Console.WriteLine(p.Name + " removed from cart");
            }
            else
            {
                Console.WriteLine("Product not found");
            }
        }

        public void DisplayCart()
        {
            Console.WriteLine("\nShopping Cart:");

            foreach (Product p in cart)
            {
                Console.WriteLine(
                    p.Id + " " + p.Name + " Rs." + p.Price);
            }

            double total = cart.Sum(p => p.Price);

            Console.WriteLine("Total Amount: Rs." + total);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ShoppingCart cart = new ShoppingCart();

            cart.AddProduct(new Product(1, "Laptop", 50000));
            cart.AddProduct(new Product(2, "Mouse", 500));
            cart.AddProduct(new Product(3, "Keyboard", 1000));

            cart.DisplayCart();

            cart.RemoveProduct(2);

            cart.DisplayCart();
        }
    }
}
