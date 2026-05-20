using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Interfaces
{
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