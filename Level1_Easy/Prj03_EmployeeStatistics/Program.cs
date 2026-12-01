namespace Prj03_EmployeeStatistics
{
    internal class Program
    {
        static void Main()
        {
            //Mock data
            List<Employee> employees = [
                new(1, "Nam", "IT", 20000000),
                new(2, "Lan", "HR", 15000000),
                new(3, "Minh", "IT", 25000000),
                new(4, "Hoa", "Finance", 18000000),
                new(5, "Tuan", "HR", 16000000),
                new(6, "Linh", "IT", 22000000),
            ];

            Console.WriteLine("--- Employees with Department = IT ---");
            var t1 = employees.Where(x => x.Department.Equals("IT"));
            if (t1.Any())
            {
                foreach (var employee in t1)
                {
                    Console.WriteLine(employee.Name);
                }
            } else Console.WriteLine("No employees found.");

            var t2 = employees.Sum(x => x.Salary);
            Console.WriteLine($"Total payroll = {t2}");

            var t3_max = employees.Max(x => x.Salary);
            var t3_min = employees.Min(x => x.Salary);
            Console.WriteLine("Highest and lowest salary: ");
            Console.WriteLine($"Max = {t3_max} and min = {t3_min}");

            var t4 = employees.Count(x => x.Department.Equals("HR"));
            Console.WriteLine($"Number of employees with Department = HR: {t4}");

            var t5 = employees.All(x => x.Salary > 10000000);
            Console.WriteLine($"All employees have salary > 10.000.000: {t5}");

            var t6 = employees.Any(x => x.Department.Equals("Marketing"));
            Console.WriteLine($"Company has employee with Department = Marketing? {t6}");
        }

        public record Employee(int Id, string Name, string Department, decimal Salary);
    }
}
