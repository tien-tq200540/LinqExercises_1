namespace Prj05_ProductCategoryAnalysis
{
    internal class Program
    {
        static void Main()
        {
            //Mock data
            List<Product> products = [
                new(1, "Laptop", "Electronics", 20000000, 5),
                new(2, "Mouse", "Electronics", 300000, 20),
                new(3, "Shirt", "Fashion", 250000, 30),
                new(4, "Jeans", "Fashion", 500000, 10),
                new(5, "Book", "Education", 100000, 50),
                new(6, "Notebook", "Education", 50000, 100),
                new(7, "Keyboard", "Electronics", 800000, 15),
            ];

            List<ProductReport> productReports = [];
            List<CategoryReport> categoryReports = [];

            var categoryGroups = products.GroupBy(x => x.Category);
            foreach (var categoryGroup in categoryGroups)
            {
                foreach (var product in categoryGroup)
                {
                    productReports.Add(new(product.Name, product.Price * product.QuantitySold));
                }
                categoryReports.Add(new(categoryGroup.Key, categoryGroup.Count(), categoryGroup.Sum(x => x.Price * x.QuantitySold)));
            }

            //t1 + t3 + t4 + t6
            Console.WriteLine("--- Categories solutions ---");
            foreach (var categoryReport in categoryReports)
            {
                Console.WriteLine($"Category: {categoryReport.Category}, count = {categoryReport.Count}, totalRevenue = {categoryReport.ToTalRevenue}");
            }
            Console.WriteLine();
            var listCategoryWithTotalRevenueDescending = categoryReports.OrderByDescending(x => x.ToTalRevenue);
            Console.WriteLine("List of category by total revenue descending");
            foreach (var category in listCategoryWithTotalRevenueDescending)
            {
                Console.WriteLine(category.Category);
            }
            Console.WriteLine();

            //t2 + t5
            Console.WriteLine("--- Revenue foreach product ---");
            foreach (var productReport in productReports)
            {
                Console.WriteLine($"{productReport.Name} has revenue = {productReport.Revenue}");
            }
            var highestRevenueProduct = productReports.MaxBy(x => x.Revenue);
            Console.WriteLine($"Product {highestRevenueProduct!.Name} has highest revenue = {highestRevenueProduct.Revenue}");
        }

        public record Product(int Id, string Name, string Category, decimal Price, int QuantitySold);
        public record ProductReport(string Name, decimal Revenue);
        public record CategoryReport(string Category, int Count, decimal ToTalRevenue);
    }
}
