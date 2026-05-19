using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;

namespace PRN232.LMS.Repositories.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly LmsDbContext _db;

        public StudentRepository(LmsDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Student student, CancellationToken cancellationToken = default)
        {
            await _db.Students.AddAsync(student, cancellationToken);
        }

        public async Task<Student?> GetByIdAsync(int id, bool includeEnrollments = false, CancellationToken cancellationToken = default)
        {
            IQueryable<Student> q = _db.Students.AsNoTracking();
            if (includeEnrollments)
                q = q.Include(s => s.Enrollments!).ThenInclude(e => e.Course);
            return await q.FirstOrDefaultAsync(s => s.StudentId == id, cancellationToken);
        }

        public async Task<(IEnumerable<Student> Items, int TotalItems)> GetPagedAsync(string? search, string? sort, int page, int size, CancellationToken cancellationToken = default)
        {
            var q = _db.Students.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(s => s.FullName!.Contains(search) || s.Email!.Contains(search));
            }

            // parse sort tokens
            var sortTokens = new List<(string Prop, bool Desc)>();
            if (!string.IsNullOrWhiteSpace(sort))
            {
                foreach (var token in sort.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    var t = token.Trim();
                    var descending = t.StartsWith("-");
                    var prop = descending ? t[1..] : t;
                    sortTokens.Add((prop, descending));
                }
            }

            if (!sortTokens.Any())
            {
                // default
                sortTokens.Add(("studentId", false));
            }

            // If fullName sort requested, we will materialize and perform Vietnamese-style name sorting in-memory.
            var hasFullNameSort = sortTokens.Any(st => st.Prop.Equals("fullName", StringComparison.OrdinalIgnoreCase));

            if (hasFullNameSort)
            {
                // compute total via SQL, then materialize and sort in-memory
                var total = await q.CountAsync(cancellationToken);
                var list = await q.ToListAsync(cancellationToken); // materialize: tradeoff explained below

                // reusable helper: split full name into components (FirstName = given name, MiddleName = middle, LastName = family name)
                static (string FirstName, string MiddleName, string LastName) SplitVietnameseName(string? fullName)
                {
                    if (string.IsNullOrWhiteSpace(fullName)) return (string.Empty, string.Empty, string.Empty);
                    var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length == 0) return (string.Empty, string.Empty, string.Empty);
                    if (parts.Length == 1) return (parts[0], string.Empty, string.Empty); // Only one token -> treat as FirstName
                    var firstName = parts[^1]; // given name
                    var lastName = parts[0];   // family name
                    var middle = parts.Length > 2 ? string.Join(' ', parts.Skip(1).Take(parts.Length - 2)) : string.Empty;
                    return (firstName, middle, lastName);
                }

                // functions to get keys for ordering
                static string KeyFirst(Student s) => SplitVietnameseName(s.FullName).FirstName;
                static string KeyMiddle(Student s) => SplitVietnameseName(s.FullName).MiddleName;
                static string KeyLast(Student s) => SplitVietnameseName(s.FullName).LastName;

                IOrderedEnumerable<Student>? ordered = null;

                foreach (var (Prop, Desc) in sortTokens)
                {
                    if (Prop.Equals("fullName", StringComparison.OrdinalIgnoreCase))
                    {
                        if (ordered == null)
                        {
                            ordered = Desc
                                ? list.OrderByDescending(KeyFirst).ThenByDescending(KeyMiddle).ThenByDescending(KeyLast)
                                : list.OrderBy(KeyFirst).ThenBy(KeyMiddle).ThenBy(KeyLast);
                        }
                        else
                        {
                            ordered = Desc
                                ? ordered.ThenByDescending(KeyFirst).ThenByDescending(KeyMiddle).ThenByDescending(KeyLast)
                                : ordered.ThenBy(KeyFirst).ThenBy(KeyMiddle).ThenBy(KeyLast);
                        }
                    }
                    else if (Prop.Equals("dateOfBirth", StringComparison.OrdinalIgnoreCase))
                    {
                        if (ordered == null)
                            ordered = Desc ? list.OrderByDescending(s => s.DateOfBirth) : list.OrderBy(s => s.DateOfBirth);
                        else
                            ordered = Desc ? ordered.ThenByDescending(s => s.DateOfBirth) : ordered.ThenBy(s => s.DateOfBirth);
                    }
                    else if (Prop.Equals("studentId", StringComparison.OrdinalIgnoreCase))
                    {
                        if (ordered == null)
                            ordered = Desc ? list.OrderByDescending(s => s.StudentId) : list.OrderBy(s => s.StudentId);
                        else
                            ordered = Desc ? ordered.ThenByDescending(s => s.StudentId) : ordered.ThenBy(s => s.StudentId);
                    }
                    else
                    {
                        // ignore unknown props
                    }
                }

                var final = (ordered ?? list.OrderBy(s => s.StudentId))
                    .Skip((page - 1) * size).Take(size).ToList();

                return (final, total);
            }
            else
            {
                // Server-side ordering (EF Core) for other fields
                var first = true;
                foreach (var (prop, descending) in sortTokens)
                {
                    if (prop.Equals("dateOfBirth", StringComparison.OrdinalIgnoreCase))
                        q = ApplyOrder(q, s => s.DateOfBirth, descending, first);
                    else if (prop.Equals("studentId", StringComparison.OrdinalIgnoreCase))
                        q = ApplyOrder(q, s => s.StudentId, descending, first);
                    else
                    {
                        // unknown prop or fullName (shouldn't be here) - fallback to FullName server-side
                        if (prop.Equals("fullName", StringComparison.OrdinalIgnoreCase))
                            q = ApplyOrder(q, s => s.FullName!, descending, first);
                    }

                    first = false;
                }

                var total = await q.CountAsync(cancellationToken);
                var items = await q.Skip((page - 1) * size).Take(size).ToListAsync(cancellationToken);
                return (items, total);
            }
        }

        private static IQueryable<T> ApplyOrder<T, TKey>(IQueryable<T> source, System.Linq.Expressions.Expression<Func<T, TKey>> keySelector, bool descending, bool first)
        {
            if (first)
                return descending ? source.OrderByDescending(keySelector) : source.OrderBy(keySelector);

            // ThenBy requires IQueryable<T> typed as IOrderedQueryable<T>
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