using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Models;
using PRN232.LMS.Services.Interfaces;
using System.Dynamic;
using PRN232.LMS.Services.BusinessModels;
using System.Linq;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _service;
        public EnrollmentsController(IEnrollmentService service)
        {
            _service = service;
        }

        // GET /api/enrollments
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] string? search,
            [FromQuery] string? sort,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10,
            [FromQuery] string? fields = null,
            [FromQuery] string? expand = null)
        {
            var expandSet = (expand ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries).Select(e => e.Trim().ToLower()).ToHashSet();
            var expandStudent = expandSet.Contains("student");
            var expandCourse = expandSet.Contains("course");

            var (items, pageNum, pageSize, totalItems, totalPages) = await _service.GetPagedAsync(search, sort, page, size, expandStudent, expandCourse);

            var shaped = items.Select(i => ShapeEnrollment(i, fields, expandStudent, expandCourse)).ToList();

            var response = new
            {
                success = true,
                message = "Request processed successfully",
                data = shaped,
                pagination = new
                {
                    page = pageNum,
                    pageSize = pageSize,
                    totalItems,
                    totalPages
                },
                errors = (object?)null
            };

            return Ok(response);
        }

        private object ShapeEnrollment(EnrollmentModel model, string? fields, bool includeStudent, bool includeCourse)
        {
            // If no fields requested, return full EnrollmentResponse + expansions (if any)
            if (string.IsNullOrWhiteSpace(fields))
            {
                return new EnrollmentResponse
                {
                    EnrollmentId = model.EnrollmentId,
                    StudentId = model.StudentId,
                    CourseId = model.CourseId,
                    EnrollDate = model.EnrollDate,
                    Status = model.Status,
                    Student = includeStudent && model.Student != null
                        ? new
                        {
                            studentId = model.Student.StudentId,
                            fullName = model.Student.FullName,
                            email = model.Student.Email
                        }
                        : null,
                    Course = includeCourse && model.Course != null
                        ? new
                        {
                            courseId = model.Course.CourseId,
                            courseName = model.Course.CourseName,
                            semesterId = model.Course.SemesterId
                        }
                        : null
                };
            }

            // When fields are provided — apply them only to root Enrollment fields.
            // Expansions must still be included if requested.
            var fieldSet = fields.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(f => f.Trim().ToLower()).ToHashSet();
            IDictionary<string, object?> exp = new ExpandoObject();

            if (fieldSet.Contains("enrollmentid")) exp["enrollmentId"] = model.EnrollmentId;
            if (fieldSet.Contains("studentid")) exp["studentId"] = model.StudentId;
            if (fieldSet.Contains("courseid")) exp["courseId"] = model.CourseId;
            if (fieldSet.Contains("enrolldate")) exp["enrollDate"] = model.EnrollDate;
            if (fieldSet.Contains("status")) exp["status"] = model.Status;

            // Always include expanded objects when requested — fields selection must not remove them.
            if (includeStudent && model.Student != null)
            {
                exp["student"] = new
                {
                    studentId = model.Student.StudentId,
                    fullName = model.Student.FullName,
                    email = model.Student.Email,
                    dateOfBirth = model.Student.DateOfBirth
                };
            }

            if (includeCourse && model.Course != null)
            {
                exp["course"] = new
                {
                    courseId = model.Course.CourseId,
                    courseName = model.Course.CourseName,
                    semesterId = model.Course.SemesterId
                };
            }

            return exp;
        }
    }
    public interface IStudentRepository
    {
        Task<Student?> GetByIdAsync(int id, bool includeEnrollments = false, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Student> Items, int TotalItems)> GetPagedAsync(
            string? search,
            string? sort,
            int page,
            int size,
            bool includeEnrollments = false,
            bool includeCourse = false,
            CancellationToken cancellationToken = default);
        Task AddAsync(Student student, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}