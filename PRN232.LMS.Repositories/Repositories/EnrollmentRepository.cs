using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;
using System.Linq.Expressions;

namespace PRN232.LMS.Repositories.Repositories
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly LmsDbContext _db;

        public EnrollmentRepository(LmsDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Enrollment enrollment, CancellationToken cancellationToken = default)
        {
            await _db.Enrollments.AddAsync(enrollment, cancellationToken);
        }

        public async Task<Enrollment?> GetByIdAsync(int id, bool includeStudent = false, bool includeCourse = false, CancellationToken cancellationToken = default)
        {
            IQueryable<Enrollment> q = _db.Enrollments.AsNoTracking();

            if (includeStudent)
                q = q.Include(e => e.Student);
            if (includeCourse)
                q = q.Include(e => e.Course);

            return await q.FirstOrDefaultAsync(e => e.EnrollmentId == id, cancellationToken);
        }

        public async Task<(IEnumerable<Enrollment> Items, int TotalItems)> GetPagedAsync(string? search, string? sort, int page, int size, bool includeStudent = false, bool includeCourse = false, CancellationToken cancellationToken = default)
        {
            IQueryable<Enrollment> q = _db.Enrollments.AsNoTracking();

            // includes
            if (includeStudent)
                q = q.Include(e => e.Student);
            if (includeCourse)
                q = q.Include(e => e.Course);

            // search: by status or student full name
            if (!string.IsNullOrWhiteSpace(search))
            {
                var kw = search.Trim();
                q = q.Where(e => e.Status!.Contains(kw) || (e.Student != null && e.Student.FullName!.Contains(kw)));
            }

            // parse sort tokens
            var first = true;
            if (!string.IsNullOrWhiteSpace(sort))
            {
                foreach (var token in sort.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    var t = token.Trim();
                    var desc = t.StartsWith("-");
                    var prop = desc ? t[1..] : t;

                    if (prop.Equals("enrollmentId", StringComparison.OrdinalIgnoreCase))
                        q = ApplyOrder(q, e => e.EnrollmentId, desc, first);
                    else if (prop.Equals("enrollDate", StringComparison.OrdinalIgnoreCase))
                        q = ApplyOrder(q, e => e.EnrollDate, desc, first);
                    else if (prop.Equals("status", StringComparison.OrdinalIgnoreCase))
                        q = ApplyOrder(q, e => e.Status!, desc, first);
                    else
                        ; // ignore unknown props

                    first = false;
                }
            }
            else
            {
                q = q.OrderBy(e => e.EnrollmentId);
            }

            var total = await q.CountAsync(cancellationToken);
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync(cancellationToken);
            return (items, total);
        }

        private static IQueryable<T> ApplyOrder<T, TKey>(IQueryable<T> source, Expression<Func<T, TKey>> keySelector, bool descending, bool first)
        {
            if (first)
                return descending ? source.OrderByDescending(keySelector) : source.OrderBy(keySelector);

            if (source is IOrderedQueryable<T> ordered)
                return descending ? ordered.ThenByDescending(keySelector) : ordered.ThenBy(keySelector);

            return descending ? source.OrderByDescending(keySelector) : source.OrderBy(keySelector);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _db.SaveChangesAsync(cancellationToken);
        }
    }
}