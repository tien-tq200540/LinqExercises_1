namespace Prj01_StudentScoreFiltering
{
    internal class Program
    {
        static void Main()
        {
            //Mock data
            List<Student> students =
            [
                new Student(1, "An", 20, 8.5),
                new Student(2, "Binh", 21, 6.5),
                new Student(3, "Cuong", 19, 9.2),
                new Student(4, "Dung", 22, 4.5),
                new Student(5, "Giang", 20, 7.8),
                new Student(6, "Huy", 21, 5.0)
            ];

            var t1 = students.Where(x => x.Score >= 7);
            Console.WriteLine("--- Students with score >= 7 ---");
            if (t1.Any())
            {
                foreach (var student in t1)
                {
                    Console.WriteLine($"{student.Name} with score = {student.Score}");
                }
            } else Console.WriteLine("No students found.");

            var t2 = students.Where(x => 20 <= x.Age && x.Age <= 21);
            Console.WriteLine("--- Students aged 20-21 ---");
            if (t2.Any())
            {
                foreach (var student in t2)
                {
                    Console.WriteLine($"{student.Name} with age = {student.Age}");
                }
            } else Console.WriteLine("No students found.");

            var t3 = students.Where(x => x.Score < 5).Select(x => x.Name);
            Console.WriteLine("--- Students with score < 5 ---");
            if (t3.Any())
            {
                foreach (var student in t3)
                {
                    Console.WriteLine(student);
                }
            } else Console.WriteLine("No students found.");

            var t4 = students.OrderByDescending(x => x.Score);
            Console.WriteLine("--- Students sorted by score (descending) ---");
            foreach (var student in t4)
            {
                Console.WriteLine($"{student.Name} with score = {student.Score}");
            }

            var t5 = students.Where(x => 6 <= x.Score && x.Score < 8).OrderBy(x => x.Age);
            Console.WriteLine("--- Students with score >= 6 and < 8, sorted by age (ascending) ---");
            if (t5.Any())
            {
                foreach (var student in t5)
                {
                    Console.WriteLine($"{student.Name} with score = {student.Score}");
                }
            } else Console.WriteLine("No students found.");
        }
    }

    public record Student(int Id, string Name, int Age, double Score);
}
