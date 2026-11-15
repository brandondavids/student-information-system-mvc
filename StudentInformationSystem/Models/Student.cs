namespace StudentInformationSystem.Models
{
    public class Student
    {
        // declaring getter and setter
        // structure:
        /*
         * NIM
         * Name
         * Major
         * Semester
         * GPA
         */

        public string NIM { get; set; } = "";
        public string Name { get; set; } = "";
        public string Major { get; set; } = "";
        public int Semester { get; set; } = 0;
        public double GPA { get; set; } = 0.0;
    }
}
