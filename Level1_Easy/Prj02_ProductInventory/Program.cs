namespace Prj02_ProductInventory
{
    internal class Program
    {
        static void Main()
        {
            //Mock data

            List<Product> products = [
                new(1, "Laptop", 25000000, 5),
                new(2, "Mouse", 300000, 20),
                new(3, "Keyboard", 800000, 0),
                new(4, "Monitor", 4500000, 8),
                new(5, "Headphone", 1200000, 12),
                new(6, "Webcam", 900000, 3)
            ];
            
            var t1 = products.Where(x => x.Quantity > 0);
            Console.WriteLine("--- Products with quantity > 0 ---");
            if (t1.Any())
            {
                foreach (var product in t1)
                {
                    Console.WriteLine($"{product.Name} with price = {product.Price} and quantity = {product.Quantity}");
                }
            } else Console.WriteLine("No products found");

            //if want to find the first product with highest price
            Console.Write("Product with highest price: ");
            var t2 = products.MaxBy(x => x.Price);
            Console.WriteLine(t2 == null ? "No products found" : $"{t2.Name} with price = {t2.Price}");

            //if want to find the list of products with highest price
            var t2_2 = products.MaxBy(x => x.Price);
            if (t2_2 != null)
            {
                var list_t2_2 = products.Where(x => x.Price == t2_2.Price);
                if (list_t2_2.Any())
                {
                    Console.WriteLine("--- List of products with highest price ---");
                    foreach (var list_t2_2_member in list_t2_2)
                    {
                        Console.WriteLine($"{list_t2_2_member.Name} with {list_t2_2_member.Price}");
                    }
                } else Console.WriteLine("No products found");
            }

            Console.Write("Total quantity of products = ");
            var t3 = products.Sum(x => x.Quantity);
            Console.WriteLine(t3);

            Console.Write("Average price of all products = ");
            var t4 = products.Average(x => x.Price);
            Console.WriteLine(t4);

            Console.Write("Are any products out of stock? Answer = ");
            var t5 = products.Any(x => x.Quantity == 0);
            Console.WriteLine(t5);

            Console.Write("The first product is priced under 1,000,000 VND: ");
            var t6 = products.FirstOrDefault(x => x.Price < 1000000);
            Console.WriteLine(t6 == null ? "No products found" : $"{t6.Name} with price = {t6.Price}");
        }

        public record Product(int Id, string Name, decimal Price, int Quantity);
    }
}
