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
            var t2 = students.Where(x => 20 <= x.Age && x.Age <= 21);
            var t3 = students.Where(x => x.Score < 5).Select(x => x.Name);
            var t4 = students.OrderByDescending(x => x.Score);
            var t5 = students.Where(x => 6 <= x.Score && x.Score < 8).OrderBy(x => x.Age);
        }
    }

    public record Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public double Score { get; set; }

        public Student(int id, string name, int age, double score)
        {
            Id = id;
            Name = name;
            Age = age;
            Score = score;
        }
    }
}
