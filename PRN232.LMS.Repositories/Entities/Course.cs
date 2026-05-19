namespace PRN232.LMS.Repositories.Entities
{
    public class Course
    {
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public int SemesterId { get; set; }

        // navigation
        public Semester? Semester { get; set; }
    }
}