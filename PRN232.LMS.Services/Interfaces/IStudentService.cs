using PRN232.LMS.Services.BusinessModels;

namespace PRN232.LMS.Services.Interfaces
{
    public interface IStudentService
    {
        Task<StudentModel?> GetByIdAsync(int id, bool expandEnrollments = false, bool expandCourse = false, CancellationToken cancellationToken = default);
        Task<(IEnumerable<StudentModel> Items, int Page, int PageSize, int TotalItems, int TotalPages)> GetPagedAsync(
            string? search,
            string? sort,
            int page,
            int size,
            bool expandEnrollments = false,
            bool expandCourse = false,
            CancellationToken cancellationToken = default);
    }
}