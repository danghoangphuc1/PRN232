using System;
using System.Collections.Generic;

namespace PRN232.LMS.Services.BusinessModels
{
    public class StudentModel
    {
        public int StudentId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public IEnumerable<EnrollmentModel>? Enrollments { get; set; } = new List<EnrollmentModel>();
    }

    public class EnrollmentModel
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollDate { get; set; }
        public string? Status { get; set; }

        // optional expansions
        public StudentModel? Student { get; set; }
        public CourseModel? Course { get; set; }
    }

    public class CourseModel
    {
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public int SemesterId { get; set; }
    }
}