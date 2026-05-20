using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<Enrollment?> GetByIdAsync(int id, bool includeStudent = false, bool includeCourse = false, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Enrollment> Items, int TotalItems)> GetPagedAsync(
            string? search,
            string? sort,
            int page,
            int size,
            bool includeStudent = false,
            bool includeCourse = false,
            CancellationToken cancellationToken = default);
        Task AddAsync(Enrollment enrollment, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}