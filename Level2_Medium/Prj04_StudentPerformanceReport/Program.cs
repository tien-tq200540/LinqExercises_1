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

            if (students.Count == 0)
            {
                Console.WriteLine("Nothing here!");
                return;
            }

            List<ClassReport> classReports = [];

            var classGroups = students.GroupBy(x => x.ClassName);
            double averageScore, maxScore;
            int numberOfStudentWithScoreHigherOrEqualTo8;
            foreach (var classGroup in classGroups)
            {
                averageScore = classGroup.Average(x => x.Score);
                maxScore = classGroup.Max(x => x.Score);
                //Get if only need one
                var OneStudentWithHighestScore = classGroup.MaxBy(x => x.Score);
                //Get an IEnumerable if need all
                var listHighestScoreStudent = classGroup.Where(x => x.Score == maxScore);
                numberOfStudentWithScoreHigherOrEqualTo8 = classGroup.Count(x => x.Score >= 8);
                Console.WriteLine($"{classGroup.Key}, {classGroup.Count()}, {averageScore:F2}, {maxScore}, {numberOfStudentWithScoreHigherOrEqualTo8}");
                Console.WriteLine($"One student with highest score: {OneStudentWithHighestScore!.Name}");
                Console.WriteLine("List of students with highest score:");
                foreach (var student in listHighestScoreStudent)
                {
                    Console.WriteLine(student.Name);
                }

                classReports.Add(new(classGroup.Key, averageScore, maxScore));

                Console.WriteLine("-----------");
            }

            Console.WriteLine("List of class names with average score descending:");

            var t5 = classReports.OrderByDescending(classReport => classReport.AverageScore);
            foreach (var classReport in t5)
            {
                Console.WriteLine(classReport.ClassName);
            }
            /*
             * if using LinQ on GroupBy result
             * 
            var t5 = classGroups.OrderByDescending(className => className.Average(x => x.Score));
            foreach (var className in t5)
            {
                Console.WriteLine(className.Key);
            }
            */

            Console.WriteLine("List of class names with average score > 8:");
            var t6 = classReports.Where(classReport => classReport.AverageScore > 8);
            foreach (var classReport in t6)
            {
                Console.WriteLine(classReport.ClassName);
            }
            /*
             * if using LinQ on GroupBy result
             * 
            var t6 = classGroups.Where(className => className.Average(x => x.Score) > 8);
            foreach (var className in t6)
            {
                Console.WriteLine(className.Key);
            }
            */
        }

        public record Student(int Id, string Name, string ClassName, double Score);
        public record ClassReport(string ClassName, double AverageScore, double MaxScore);
    }
}
