using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.BusinessModels;
using PRN232.LMS.Services.Interfaces;


namespace PRN232.LMS.Services.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<StudentModel?> GetByIdAsync(int id, bool expandEnrollments = false, bool expandCourse = false, CancellationToken cancellationToken = default)
        {
            var entity = await _repo.GetByIdAsync(id, includeEnrollments: expandEnrollments, cancellationToken);
            if (entity == null) return null;
            return Map(entity, expandEnrollments, expandCourse);
        }

        public async Task<(IEnumerable<StudentModel> Items, int Page, int PageSize, int TotalItems, int TotalPages)> GetPagedAsync(string? search, string? sort, int page, int size, bool expandEnrollments = false, bool expandCourse = false, CancellationToken cancellationToken = default)
        {
            var (items, total) = await _repo.GetPagedAsync(search, sort, page, size, expandEnrollments, expandCourse, cancellationToken);
            var models = items.Select(s => Map(s, expandEnrollments, expandCourse));
            var totalPages = (int)Math.Ceiling(total / (double)size);
            return (models, page, size, total, totalPages);
        }

        private static StudentModel Map(Student s, bool expandEnrollments, bool expandCourse)
        {
            return new StudentModel
            {
                StudentId = s.StudentId,
                FullName = s.FullName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth,
                Enrollments = expandEnrollments && s.Enrollments != null
                    ? s.Enrollments.Select(e => new EnrollmentModel
                    {
                        EnrollmentId = e.EnrollmentId,
                        CourseId = e.CourseId,
                        EnrollDate = e.EnrollDate,
                        Status = e.Status,
                        Course = expandCourse && e.Course != null
                            ? new CourseModel
                            {
                                CourseId = e.Course.CourseId,
                                CourseName = e.Course.CourseName,
                                SemesterId = e.Course.SemesterId
                            }
                            : null
                    })
                    : null
            };
        }

        public Task<StudentModel?> GetByIdAsync(int id, bool expandEnrollments = false, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<(IEnumerable<StudentModel> Items, int Page, int PageSize, int TotalItems, int TotalPages)> GetPagedAsync(string? search, string? sort, int page, int size, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}