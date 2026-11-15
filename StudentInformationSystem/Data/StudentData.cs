using StudentInformationSystem.Models;

namespace StudentInformationSystem.Data
{
    // provides sample student information
    // both MVC and API controllers will use this data
    public static class StudentData
    {
        // in-memory collection of students
        public static readonly List<Student> Students = new()
        {
            new Student
            {
                NIM = "2481001",
                Name = "Brandon David Myron Mangiring Sinambela",
                Major = "Informatics Engineering",
                Semester = 5,
                GPA = 3.86
            },
            new Student
            {
                NIM = "2481022",
                Name = "Ronald Saut Manurung",
                Major = "Informatics Engineering",
                Semester = 5,
                GPA = 4.00
            },
            new Student
            {
                NIM = "2481051",
                Name = "Ivan Miracle Halim",
                Major = "Informatics Engineering",
                Semester = 5,
                GPA = 3.99
            }
        };
    }
}
