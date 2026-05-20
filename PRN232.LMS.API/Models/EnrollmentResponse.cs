using System;

namespace PRN232.LMS.API.Models
{
    public class EnrollmentResponse
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollDate { get; set; }
        public string? Status { get; set; }

        public object? Student { get; set; }
        public object? Course { get; set; }
    }
}