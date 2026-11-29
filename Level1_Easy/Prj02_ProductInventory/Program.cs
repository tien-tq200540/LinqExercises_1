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
            foreach (var product in t1)
            {
                Console.WriteLine(product);
            }

            var t2 = products.MaxBy(x => x.Price);
            Console.WriteLine(t2 == null ? "Wrong key" : t2);

            var t3 = products.Sum(x => x.Quantity);
            Console.WriteLine(t3);

            var t4 = products.Average(x => x.Price);
            Console.WriteLine(t4);

            var t5 = products.Exists(x => x.Quantity == 0);
            Console.WriteLine(t5);

            var t6 = products.FirstOrDefault(x => x.Price < 1000000);
            Console.WriteLine(t6 == null ? "Nothing" : t6);
        }

        public record Product(int Id, string Name, decimal Price, int Quantity);
    }
}
