using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.BusinessModels;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Services.Interfaces;

namespace PRN232.LMS.Services.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _repo;
        public EnrollmentService(IEnrollmentRepository repo)
        {
            _repo = repo;
        }

        public async Task<EnrollmentModel?> GetByIdAsync(int id, bool expandStudent = false, bool expandCourse = false, CancellationToken cancellationToken = default)
        {
            var entity = await _repo.GetByIdAsync(id, includeStudent: expandStudent, includeCourse: expandCourse, cancellationToken);
            if (entity == null) return null;
            return Map(entity, expandStudent, expandCourse);
        }

        public async Task<(IEnumerable<EnrollmentModel> Items, int Page, int PageSize, int TotalItems, int TotalPages)> GetPagedAsync(string? search, string? sort, int page, int size, bool expandStudent = false, bool expandCourse = false, CancellationToken cancellationToken = default)
        {
            var (items, total) = await _repo.GetPagedAsync(search, sort, page, size, expandStudent, expandCourse, cancellationToken);
            var models = items.Select(e => Map(e, expandStudent, expandCourse));
            var totalPages = (int)Math.Ceiling(total / (double)size);
            return (models, page, size, total, totalPages);
        }

        private static EnrollmentModel Map(Enrollment e, bool includeStudent, bool includeCourse)
        {
            return new EnrollmentModel
            {
                EnrollmentId = e.EnrollmentId,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                EnrollDate = e.EnrollDate,
                Status = e.Status,
                Student = includeStudent && e.Student != null
                    ? new StudentModel
                    {
                        StudentId = e.Student.StudentId,
                        FullName = e.Student.FullName,
                        Email = e.Student.Email,
                        DateOfBirth = e.Student.DateOfBirth
                    }
                    : null,
                Course = includeCourse && e.Course != null
                    ? new CourseModel
                    {
                        CourseId = e.Course.CourseId,
                        CourseName = e.Course.CourseName,
                        SemesterId = e.Course.SemesterId
                    }
                    : null
            };
        }
    }
}   