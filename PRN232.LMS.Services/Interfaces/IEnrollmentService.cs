using PRN232.LMS.Services.BusinessModels;

namespace PRN232.LMS.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<(IEnumerable<EnrollmentModel> Items, int Page, int PageSize, int TotalItems, int TotalPages)> GetPagedAsync(
            string? search,
            string? sort,
            int page,
            int size,
            bool expandStudent = false,
            bool expandCourse = false,
            CancellationToken cancellationToken = default);

        Task<EnrollmentModel?> GetByIdAsync(int id, bool expandStudent = false, bool expandCourse = false, CancellationToken cancellationToken = default);
    }
}