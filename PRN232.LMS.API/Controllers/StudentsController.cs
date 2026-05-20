using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Models;
using PRN232.LMS.Services.BusinessModels;
using PRN232.LMS.Services.Interfaces;
using System.Dynamic;


namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;
        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        // GET /api/students
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] string? search,
            [FromQuery] string? sort,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10,
            [FromQuery] string? fields = null,
            [FromQuery] string? expand = null)
        {
            var expandSet = (expand ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim().ToLower())
                .ToHashSet();

            // accept both singular and plural "enrollment"/"enrollments"
            var expandEnrollments = expandSet.Contains("enrollments") || expandSet.Contains("enrollment");
            var expandCourse = expandSet.Contains("course");

            var (items, pageNum, pageSize, totalItems, totalPages) = await _service.GetPagedAsync(search, sort, page, size, expandEnrollments, expandCourse);

            var shaped = items.Select(i => ShapeStudent(i, fields, expandEnrollments, expandCourse)).ToList();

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

        // GET /api/students/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, [FromQuery] string? expand = null)
        {
            var expandSet = (expand ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim().ToLower())
                .ToHashSet();

            var expandEnrollments = expandSet.Contains("enrollments") || expandSet.Contains("enrollment");
            var expandCourse = expandSet.Contains("course");

            var model = await _service.GetByIdAsync(id, expandEnrollments, expandCourse);
            if (model == null)
                return NotFound(new ApiResponse { Success = false, Message = "Student not found", Data = null, Errors = null });

            var shaped = ShapeStudent(model, null, expandEnrollments, expandCourse);
            return Ok(new ApiResponse { Success = true, Message = "Request processed successfully", Data = shaped, Errors = null });
        }

        private object ShapeStudent(StudentModel model, string? fields, bool includeEnrollments, bool includeCourse)
        {
            // If no fields requested, return full StudentResponse + expansions (if any)
            if (string.IsNullOrWhiteSpace(fields))
            {
                return new
                {
                    studentId = model.StudentId,
                    fullName = model.FullName,
                    email = model.Email,
                    dateOfBirth = model.DateOfBirth,
                    enrollments = includeEnrollments && model.Enrollments != null
                        ? model.Enrollments.Select(e => new
                        {
                            enrollmentId = e.EnrollmentId,
                            courseId = e.CourseId,
                            enrollDate = e.EnrollDate,
                            status = e.Status,
                            course = includeCourse && e.Course != null ? new { courseId = e.Course.CourseId, courseName = e.Course.CourseName, semesterId = e.Course.SemesterId } : null
                        })
                        : null
                };
            }

            // fields provided -> apply only to root Student fields, but still attach expansions if requested
            var fieldSet = fields.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(f => f.Trim().ToLower()).ToHashSet();
            IDictionary<string, object?> exp = new ExpandoObject();

            if (fieldSet.Contains("studentid")) exp["studentId"] = model.StudentId;
            if (fieldSet.Contains("fullname")) exp["fullName"] = model.FullName;
            if (fieldSet.Contains("email")) exp["email"] = model.Email;
            if (fieldSet.Contains("dateofbirth")) exp["dateOfBirth"] = model.DateOfBirth;

            // Always include expanded objects when requested — fields selection must not remove them.
            if (includeEnrollments && model.Enrollments != null)
            {
                exp["enrollments"] = model.Enrollments.Select(e => new
                {
                    enrollmentId = e.EnrollmentId,
                    courseId = e.CourseId,
                    enrollDate = e.EnrollDate,
                    status = e.Status,
                    course = includeCourse && e.Course != null ? new { courseId = e.Course.CourseId, courseName = e.Course.CourseName, semesterId = e.Course.SemesterId } : null
                });
            }

            return exp;
        }
    }
}