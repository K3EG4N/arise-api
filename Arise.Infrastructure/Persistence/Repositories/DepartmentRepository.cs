using Arise.Application.Interfaces.Repository;
using Arise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arise.Infrastructure.Persistence.Repositories
{
    public class DepartmentRepository : Repository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(AriseDbContext context) : base(context) { }

        public async Task<string> GenerateNextCodeAsync()
        {
            var last = await _context.Departments
                .Where(x => x.Code.StartsWith("D"))
                .OrderByDescending(x => x.Code)
                .FirstOrDefaultAsync();

            var nextNumber = last is not null && int.TryParse(last.Code[1..], out var lastNumber)
                ? lastNumber + 1
                : 1;

            return $"D{nextNumber:D3}";
        }
    }
}
