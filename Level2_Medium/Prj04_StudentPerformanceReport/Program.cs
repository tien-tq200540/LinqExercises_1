namespace Prj04_StudentPerformanceReport
{
    internal class Program
    {
        static void Main()
        {
            //Mock data
            List<Student> students = [
                new(1, "An", "CNTT1", 8.5),
                new(2, "Binh", "CNTT1", 7.0),
                new(3, "Cuong", "CNTT1", 9.0),
                new(4, "Dung", "CNTT2", 6.5),
                new(5, "Giang", "CNTT2", 8.0),
                new(6, "Huy", "CNTT2", 5.5),
                new(7, "Khanh", "CNTT3", 9.5),
                new(8, "Lan", "CNTT3", 8.5)
            ];

            //t1 to t5
            var classNames = students.DistinctBy(x => x.ClassName).Select(x => x.ClassName);
            List<KeyValuePair<string, double>> classAverage = [];
            foreach (var className  in classNames)
            {
                var listStudentWithClassName = students.Where(x => x.ClassName == className).ToList();
                var averageScore = listStudentWithClassName.Average(x => x.Score);
                classAverage.Add(new(className, averageScore));
                var maxScore = listStudentWithClassName.Max(x => x.Score);
                var listHighestScoreStudent = listStudentWithClassName.Where(x => x.Score == maxScore);
                var numberOfStudentWithScoreHigherThan8 = listStudentWithClassName.Count(x => x.Score >= 8);

                Console.WriteLine($"{className}, {listStudentWithClassName.Count}, {averageScore:F2}, {maxScore}, {numberOfStudentWithScoreHigherThan8}");
            }

            //t5
            var classAverageAfterSort = classAverage.OrderByDescending(x => x.Value);
            foreach(var classObj in classAverageAfterSort)
            {
                Console.WriteLine(classObj.Key);
            }
            Console.WriteLine("------------");

            //t6
            var classWithAverageHigherThan8 = classAverage.Where(x => x.Value > 8);
            foreach (var classObj in classWithAverageHigherThan8)
            {
                Console.WriteLine(classObj.Key);
            }
        }

        public record Student(int Id, string Name, string ClassName, double Score);
    }
}
